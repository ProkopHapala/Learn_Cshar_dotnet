using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenCL;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using System;
using System.Runtime.InteropServices;

// ============================================================================
// VISUAL N-BODY SIMULATION - OpenCL compute + OpenGL render
// ============================================================================
// Mouse left-drag = rotate camera | Scroll = zoom | Space = pause
// Each frame: CL computes physics → CPU reads back → GL uploads → renders points
// ============================================================================

namespace NBody_Visual;

[StructLayout(LayoutKind.Sequential)]
struct Particle
{
    public float X, Y, Z, Mass;
    public float Vx, Vy, Vz, Pad;
}

class OrbitCamera
{
    public float Distance = 8f;
    public float Theta = 0.8f;    // horizontal orbit angle
    public float Phi = 0.4f;      // vertical elevation angle
    public float Sensitivity = 2f;
    public float ZoomSpeed = 0.5f;

    private Vector2D<float> _lastPos;
    private bool _dragging = false;

    public void Update(IMouse mouse, double dt)
    {
        var pos = mouse.Position;
        if (mouse.IsButtonPressed(MouseButton.Left))
        {
            if (_dragging)
            {
                float dx = pos.X - _lastPos.X;
                float dy = pos.Y - _lastPos.Y;
                Theta += dx * Sensitivity * 0.003f;
                Phi += dy * Sensitivity * 0.003f;
                Phi = Math.Clamp(Phi, -1.4f, 1.4f);
            }
            _dragging = true;
        }
        else { _dragging = false; }
        _lastPos = new Vector2D<float>(pos.X, pos.Y);

        var scroll = mouse.ScrollWheels[0];
        Distance -= scroll.Y * ZoomSpeed;
        Distance = Math.Clamp(Distance, 1f, 50f);
    }

    public Matrix4X4<float> ViewMatrix()
    {
        float cPhi = MathF.Cos(Phi);
        float eyeX = Distance * cPhi * MathF.Sin(Theta);
        float eyeY = Distance * MathF.Sin(Phi);
        float eyeZ = Distance * cPhi * MathF.Cos(Theta);
        return Matrix4X4.CreateLookAt(
            new Vector3D<float>(eyeX, eyeY, eyeZ),
            new Vector3D<float>(0, 0, 0),
            new Vector3D<float>(0, 1, 0)
        );
    }
}

class Program
{
    const string ClKernel = @"
        typedef struct { float x,y,z,mass; float vx,vy,vz,pad; } Particle;
        __kernel void nbody(__global Particle* p, const float dt, const float G, const float soft, const int N) {
            int i = get_global_id(0); if (i >= N) return;
            float ax=0,ay=0,az=0;
            for (int j=0;j<N;j++) { if (i==j) continue;
                float dx=p[j].x-p[i].x, dy=p[j].y-p[i].y, dz=p[j].z-p[i].z;
                float d2=dx*dx+dy*dy+dz*dz+soft*soft;
                float inv=rsqrt(d2), inv3=inv*inv*inv;
                float f=G*p[j].mass*inv3;
                ax+=f*dx; ay+=f*dy; az+=f*dz;
            }
            p[i].vx+=ax*dt; p[i].vy+=ay*dt; p[i].vz+=az*dt;
            p[i].x+=p[i].vx*dt; p[i].y+=p[i].vy*dt; p[i].z+=p[i].vz*dt;
        }";

    const string VertShader = @"#version 330 core
        layout(location=0) in vec3 aPos;
        uniform mat4 mvp;
        void main() {
            gl_Position = mvp * vec4(aPos,1.0);
            float dist = length(gl_Position.xyz);
            gl_PointSize = max(2.0, 400.0 / dist);
        }";

    const string FragShader = @"#version 330 core
        out vec4 FragColor;
        void main() {
            vec2 c = gl_PointCoord - vec2(0.5);
            if (dot(c,c) > 0.25) discard;
            float shade = 1.0 - dot(c,c)*3.0;
            FragColor = vec4(0.3+shade*0.7, 0.5+shade*0.5, 1.0, 1.0);
        }";

    static IWindow window = null!;
    static GL gl = null!;
    static CL cl = null!;
    static IInputContext input = null!;
    static OrbitCamera camera = new();

    static uint vao=0, vbo=0, shader=0;
    static int mvpLoc=0;

    static nint clContext, clQueue, clBuf, clDevice;
    static nint clProgram=0, clKernel=0;
    static Particle[] particles = null!;
    static nuint particleBytes;
    static int N = 2048;
    static float dt = 0.0005f;
    static bool paused = false;
    static float[] mvpData = new float[16];

    static unsafe void Main()
    {
        var opt = WindowOptions.Default;
        opt.Size = new Vector2D<int>(1000, 800);
        opt.Title = "N-Body Visual - OpenCL+OpenGL";
        opt.FramesPerSecond = 60;
        window = Window.Create(opt);
        window.Load += OnLoad;
        window.Render += OnRender;
        window.Closing += OnClose;
        window.Run();
    }

    // ---- OpenCL setup (same pattern as working NBody_OpenCL) ----
    static unsafe void InitCL()
    {
        cl = CL.GetApi();
        byte[] buf = new byte[256]; nuint len;

        uint pc = 0; cl.GetPlatformIDs(0, null, &pc);
        nint[] platforms = new nint[pc];
        fixed (nint* p = platforms) cl.GetPlatformIDs(pc, p, null);

        uint dc = 0; DeviceType devType = DeviceType.Gpu;
        if (cl.GetDeviceIDs(platforms[0], devType, 0, null, &dc) != 0 || dc == 0) {
            devType = DeviceType.Cpu; cl.GetDeviceIDs(platforms[0], devType, 0, null, &dc);
        }
        nint[] devices = new nint[dc];
        fixed (nint* d = devices) cl.GetDeviceIDs(platforms[0], devType, dc, d, null);
        clDevice = devices[0];

        fixed (byte* nb = buf) cl.GetDeviceInfo(clDevice, DeviceInfo.Name, 256, nb, &len);
        Console.WriteLine($"OpenCL: {System.Text.Encoding.UTF8.GetString(buf,0,(int)len).TrimEnd('\0')}");

        int err;
        fixed (nint* d = devices) clContext = cl.CreateContext(null, 1, d, null, null, &err);
        clQueue = cl.CreateCommandQueue(clContext, clDevice, CommandQueueProperties.None, &err);

        // init particles
        particles = new Particle[N];
        Random rng = new(42);
        for (int i = 0; i < N; i++) {
            float r = (float)Math.Sqrt(rng.NextDouble()) * 2f;
            float th = (float)(rng.NextDouble() * 2 * Math.PI);
            float ph = (float)(Math.Acos(2 * rng.NextDouble() - 1));
            particles[i] = new Particle {
                X = r * (float)(Math.Sin(ph) * Math.Cos(th)),
                Y = r * (float)(Math.Sin(ph) * Math.Sin(th)),
                Z = r * (float)Math.Cos(ph),
                Mass = 1.0f
            };
        }

        particleBytes = (nuint)(N * sizeof(Particle));
        fixed (Particle* ptr = particles)
            clBuf = cl.CreateBuffer(clContext, MemFlags.ReadWrite | MemFlags.CopyHostPtr, particleBytes, ptr, &err);

        clProgram = cl.CreateProgramWithSource(clContext, 1, new[] { ClKernel }, null, &err);
        err = cl.BuildProgram(clProgram, 1, new[] { clDevice }, "", null, default);
        if (err != 0) {
            byte[] log = new byte[8192]; nuint ll;
            fixed (byte* lp = log) cl.GetProgramBuildInfo(clProgram, clDevice, ProgramBuildInfo.BuildLog, 8192, lp, &ll);
            Console.WriteLine($"BUILD ERROR: {System.Text.Encoding.UTF8.GetString(log,0,(int)ll)}");
            return;
        }
        clKernel = cl.CreateKernel(clProgram, "nbody", &err);
        float dtVal = dt, GVal = 1.0f, softVal = 0.1f;
        int nVal = N;
        cl.SetKernelArg(clKernel, 1, (nuint)sizeof(float), &dtVal);
        cl.SetKernelArg(clKernel, 2, (nuint)sizeof(float), &GVal);
        cl.SetKernelArg(clKernel, 3, (nuint)sizeof(float), &softVal);
        cl.SetKernelArg(clKernel, 4, (nuint)sizeof(int), &nVal);
    }

    // ---- OpenGL setup ----
    static uint CompileShader(GL gl, string src, ShaderType t)
    {
        uint s = gl.CreateShader(t);
        gl.ShaderSource(s, src); gl.CompileShader(s);
        gl.GetShader(s, ShaderParameterName.CompileStatus, out int ok);
        if (ok == 0) Console.WriteLine($"SHADER ERR: {gl.GetShaderInfoLog(s)}");
        return s;
    }

    static unsafe void OnLoad()
    {
        gl = window.CreateOpenGL();
        input = window.CreateInput();
        foreach (var k in input.Keyboards) k.KeyDown += (kb, key, sc) => {
            if (key == Key.Space) paused = !paused;
        };

        InitCL();

        gl.ClearColor(0.02f, 0.02f, 0.05f, 1.0f);
        gl.Enable(EnableCap.DepthTest);
        gl.Enable(EnableCap.ProgramPointSize);
        gl.Enable(EnableCap.Blend);
        gl.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.One);

        // shader program
        uint vs = CompileShader(gl, VertShader, ShaderType.VertexShader);
        uint fs = CompileShader(gl, FragShader, ShaderType.FragmentShader);
        shader = gl.CreateProgram();
        gl.AttachShader(shader, vs); gl.AttachShader(shader, fs);
        gl.LinkProgram(shader); gl.DeleteShader(vs); gl.DeleteShader(fs);
        gl.UseProgram(shader);
        mvpLoc = gl.GetUniformLocation(shader, "mvp");

        // VAO/VBO for particle positions
        vao = gl.GenVertexArray(); gl.BindVertexArray(vao);
        vbo = gl.GenBuffer(); gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        gl.BufferData(BufferTargetARB.ArrayBuffer, particleBytes, (void*)0, BufferUsageARB.DynamicDraw);
        gl.VertexAttribPointer(0, 3, (GLEnum)VertexAttribPointerType.Float, false, (uint)sizeof(Particle), (void*)0);
        gl.EnableVertexAttribArray(0);
    }

    static unsafe void UploadMVP(Matrix4X4<float> mvp)
    {
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 4; j++)
                mvpData[i * 4 + j] = mvp[i, j];
        fixed (float* ptr = mvpData) gl.UniformMatrix4(mvpLoc, 1, false, ptr);
    }

    static unsafe void OnRender(double frameDt)
    {
        if (input.Mice.Count > 0) camera.Update(input.Mice[0], frameDt);

        // 1. OpenCL physics step
        if (!paused)
        {
            nint bufHandle = clBuf;
            cl.SetKernelArg(clKernel, 0, (nuint)sizeof(nint), &bufHandle);
            nuint gs = (nuint)N, ls = (nuint)Math.Min(256, N);
            cl.EnqueueNdrangeKernel(clQueue, clKernel, 1, null, &gs, &ls, 0, null, null);
            cl.Finish(clQueue);
        }

        // 2. Read back positions
        fixed (Particle* ptr = particles)
            cl.EnqueueReadBuffer(clQueue, clBuf, true, 0, particleBytes, ptr, 0, null, null);

        // 3. Upload to GL
        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        fixed (Particle* ptr = particles)
            gl.BufferSubData(BufferTargetARB.ArrayBuffer, 0, particleBytes, ptr);

        // 4. Render
        gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        gl.UseProgram(shader);
        gl.BindVertexArray(vao);

        float aspect = (float)window.Size.X / window.Size.Y;
        var proj = Matrix4X4.CreatePerspectiveFieldOfView(MathF.PI / 4, aspect, 0.1f, 100f);
        var mvp = camera.ViewMatrix() * proj;
        UploadMVP(mvp);

        gl.DrawArrays(PrimitiveType.Points, 0, (uint)N);
    }

    static unsafe void OnClose()
    {
        cl.ReleaseKernel(clKernel);
        cl.ReleaseProgram(clProgram);
        cl.ReleaseMemObject(clBuf);
        cl.ReleaseCommandQueue(clQueue);
        cl.ReleaseContext(clContext);
    }
}

