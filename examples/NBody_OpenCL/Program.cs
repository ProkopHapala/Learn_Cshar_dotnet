using Silk.NET.OpenCL;
using System;
using System.Runtime.InteropServices;

namespace NBody_OpenCL;

// ============================================================================
// N-BODY GRAVITY SIMULATION - OpenCL GPU Compute (Silk.NET 2.22)
// ============================================================================
// Each work-item handles one particle and computes forces from all others.
// Struct layout MUST match OpenCL typedef exactly (8 floats = 32 bytes).
// ============================================================================

// C# struct matches OpenCL struct layout (8 floats * 4 bytes = 32 bytes)
[StructLayout(LayoutKind.Sequential)]
struct Particle
{
    public float X, Y, Z, Mass;     // 16 bytes: position + mass
    public float Vx, Vy, Vz, Pad;   // 16 bytes: velocity + padding
}

class Program
{
    const string KernelSource = @"
        typedef struct {
            float x, y, z, mass;
            float vx, vy, vz, pad;
        } Particle;

        __kernel void nbody_step(
            __global Particle* particles,
            const float dt,
            const float G,
            const float softening,
            const int N
        ) {
            int i = get_global_id(0);
            if (i >= N) return;

            Particle p = particles[i];
            float ax = 0.0f, ay = 0.0f, az = 0.0f;

            for (int j = 0; j < N; j++) {
                if (i == j) continue;
                Particle q = particles[j];
                float dx = q.x - p.x, dy = q.y - p.y, dz = q.z - p.z;
                float dist2 = dx*dx + dy*dy + dz*dz + softening*softening;
                float invDist = rsqrt(dist2);
                float invDist3 = invDist * invDist * invDist;
                float force = G * q.mass * invDist3;
                ax += force * dx; ay += force * dy; az += force * dz;
            }

            p.vx += ax * dt; p.vy += ay * dt; p.vz += az * dt;
            p.x += p.vx * dt; p.y += p.vy * dt; p.z += p.vz * dt;
            particles[i] = p;
        }";

    // Helper: initialise OpenCL and return (cl, context, queue, device)
    static unsafe (CL cl, nint context, nint queue, nint device) InitCL()
    {
        CL cl = CL.GetApi();
        byte[] buf = new byte[256]; nuint len;

        uint pc = 0;
        cl.GetPlatformIDs(0, null, &pc);
        nint[] platforms = new nint[pc];
        fixed (nint* p = platforms) cl.GetPlatformIDs(pc, p, null);

        uint dc = 0;
        DeviceType dt = DeviceType.Gpu;
        if (cl.GetDeviceIDs(platforms[0], dt, 0, null, &dc) != 0 || dc == 0) {
            dt = DeviceType.Cpu;
            cl.GetDeviceIDs(platforms[0], dt, 0, null, &dc);
        }
        nint[] devices = new nint[dc];
        fixed (nint* d = devices) cl.GetDeviceIDs(platforms[0], dt, dc, d, null);

        fixed (byte* nb = buf) cl.GetDeviceInfo(devices[0], DeviceInfo.Name, 256, nb, &len);
        Console.WriteLine($"Device: {System.Text.Encoding.UTF8.GetString(buf, 0, (int)len).TrimEnd('\0')}");

        int err;
        nint ctx;
        fixed (nint* d = devices) ctx = cl.CreateContext(null, 1, d, null, null, &err);
        nint queue = cl.CreateCommandQueue(ctx, devices[0], CommandQueueProperties.None, &err);
        return (cl, ctx, queue, devices[0]);
    }

    static unsafe void Main()
    {
        var (cl, context, queue, device) = InitCL();

        int N = 1024;           // particles (try 4096 for perf test)
        float dt = 0.001f;
        float G = 1.0f;
        float softening = 0.1f;
        int steps = 20;

        Console.WriteLine($"N-Body: N={N}, steps={steps}, total interactions={steps*(long)N*N:N0}");

        // Initialise particles in a sphere
        Random rng = new Random(42);
        Particle[] particles = new Particle[N];
        for (int i = 0; i < N; i++) {
            float r = (float)Math.Sqrt(rng.NextDouble()) * 2f;
            float theta = (float)(rng.NextDouble() * 2 * Math.PI);
            float phi = (float)(Math.Acos(2 * rng.NextDouble() - 1));
            particles[i] = new Particle {
                X = r * (float)(Math.Sin(phi) * Math.Cos(theta)),
                Y = r * (float)(Math.Sin(phi) * Math.Sin(theta)),
                Z = r * (float)Math.Cos(phi),
                Mass = 1.0f
            };
        }

        nuint bufSize = (nuint)(N * sizeof(Particle));
        int errCode;
        nint buf;
        fixed (Particle* ptr = particles)
            buf = cl.CreateBuffer(context, MemFlags.ReadWrite | MemFlags.CopyHostPtr, bufSize, ptr, &errCode);

        // Build kernel
        nint program, kernel;
        program = cl.CreateProgramWithSource(context, 1, new[] { KernelSource }, null, &errCode);
        errCode = cl.BuildProgram(program, 1, new[] { device }, "", null, default);
        if (errCode != 0) {
            byte[] log = new byte[8192]; nuint logLen;
            fixed (byte* lp = log) cl.GetProgramBuildInfo(program, device, ProgramBuildInfo.BuildLog, 8192, lp, &logLen);
            Console.WriteLine($"Build error: {System.Text.Encoding.UTF8.GetString(log, 0, (int)logLen)}");
            return;
        }
        kernel = cl.CreateKernel(program, "nbody_step", &errCode);

        // Set constant args (arg 1-4 don't change per step)
        cl.SetKernelArg(kernel, 1, sizeof(float), &dt);
        cl.SetKernelArg(kernel, 2, sizeof(float), &G);
        cl.SetKernelArg(kernel, 3, sizeof(float), &softening);
        cl.SetKernelArg(kernel, 4, sizeof(int), &N);

        nuint globalSize = (nuint)N;
        nuint localSize = (nuint)Math.Min(256, N);

        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int step = 0; step < steps; step++) {
            cl.SetKernelArg(kernel, 0, (nuint)sizeof(nint), &buf);
            cl.EnqueueNdrangeKernel(queue, kernel, 1, null, &globalSize, &localSize, 0, null, null);
            cl.Finish(queue);
            if (step % 5 == 0) Console.WriteLine($"  Step {step}/{steps}");
        }
        sw.Stop();

        // Read back
        fixed (Particle* ptr = particles)
            cl.EnqueueReadBuffer(queue, buf, true, 0, bufSize, ptr, 0, null, null);

        double totalInter = (double)steps * N * N;
        Console.WriteLine($"\nDone in {sw.ElapsedMilliseconds}ms");
        Console.WriteLine($"  Performance: {totalInter / (sw.ElapsedMilliseconds / 1000.0) / 1e9:F2} billion interactions/sec");
        Console.WriteLine($"  p[0] pos: ({particles[0].X:F4}, {particles[0].Y:F4}, {particles[0].Z:F4})");

        cl.ReleaseKernel(kernel);
        cl.ReleaseProgram(program);
        cl.ReleaseMemObject(buf);
        cl.ReleaseCommandQueue(queue);
        cl.ReleaseContext(context);
    }
}
