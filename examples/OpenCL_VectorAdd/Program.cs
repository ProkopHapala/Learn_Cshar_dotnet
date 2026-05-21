using Silk.NET.OpenCL;
using System;

namespace OpenCL_VectorAdd;

class Program
{
    const string KernelSource = @"
        __kernel void vector_add(
            __global const float *A,
            __global const float *B,
            __global float *C,
            const unsigned int count
        ) {
            int i = get_global_id(0);
            if (i < count) {
                C[i] = A[i] + B[i];
            }
        }";

    static void Main()
    {
        CL cl = CL.GetApi();

        uint platformCount = 0;
        unsafe { cl.GetPlatformIDs(0, null, &platformCount); }
        if (platformCount == 0) {
            Console.WriteLine("ERROR: No OpenCL platforms found. Install GPU drivers.");
            return;
        }

        nint[] platforms = new nint[platformCount];
        unsafe { fixed (nint* pPtr = platforms) { cl.GetPlatformIDs(platformCount, pPtr, null); } }

        byte[] nameBuf = new byte[256];
        nuint nameLen = 0;
        unsafe { fixed (byte* nb = nameBuf) { cl.GetPlatformInfo(platforms[0], PlatformInfo.Name, 256, nb, &nameLen); } }
        string platformName = System.Text.Encoding.UTF8.GetString(nameBuf, 0, (int)nameLen).TrimEnd('\0');
        Console.WriteLine($"Platform: {platformName}");

        uint deviceCount = 0;
        DeviceType deviceType = DeviceType.Gpu;
        unsafe {
            int err = cl.GetDeviceIDs(platforms[0], deviceType, 0, null, &deviceCount);
            if (err != (int)ErrorCodes.Success || deviceCount == 0) {
                Console.WriteLine("No GPU found, trying CPU...");
                deviceType = DeviceType.Cpu;
                cl.GetDeviceIDs(platforms[0], deviceType, 0, null, &deviceCount);
                if (deviceCount == 0) {
                    Console.WriteLine("ERROR: No OpenCL devices found.");
                    return;
                }
            }
        }

        nint[] devices = new nint[deviceCount];
        unsafe { fixed (nint* dPtr = devices) { cl.GetDeviceIDs(platforms[0], deviceType, deviceCount, dPtr, null); } }
        Console.WriteLine($"Devices: {deviceCount}");

        unsafe {
            fixed (byte* nb = nameBuf) {
                cl.GetDeviceInfo(devices[0], DeviceInfo.Name, 256, nb, &nameLen);
            }
            string deviceName = System.Text.Encoding.UTF8.GetString(nameBuf, 0, (int)nameLen).TrimEnd('\0');
            Console.WriteLine($"  Using: {deviceName}");
        }

        int errCode;
        nint context;
        nint queue;
        unsafe {
            fixed (nint* dPtr = devices) {
                context = cl.CreateContext(null, 1, dPtr, null, null, &errCode);
            }
            CheckError(errCode, "CreateContext");
            queue = cl.CreateCommandQueue(context, devices[0], CommandQueueProperties.None, &errCode);
            CheckError(errCode, "CreateCommandQueue");
        }

        int n = 1024 * 1024;
        float[] A = new float[n];
        float[] B = new float[n];
        float[] C = new float[n];

        for (int i = 0; i < n; i++) {
            A[i] = i;
            B[i] = i * 2f;
        }

        Console.WriteLine($"Array size: {n} floats ({n * sizeof(float) / 1024 / 1024} MB each)");

        nuint byteSize = (nuint)(n * sizeof(float));
        nint bufA, bufB, bufC;
        unsafe {
            fixed (float* ptrA = A, ptrB = B) {
                bufA = cl.CreateBuffer(context, MemFlags.ReadOnly | MemFlags.CopyHostPtr, byteSize, ptrA, &errCode);
                CheckError(errCode, "CreateBuffer A");
                bufB = cl.CreateBuffer(context, MemFlags.ReadOnly | MemFlags.CopyHostPtr, byteSize, ptrB, &errCode);
                CheckError(errCode, "CreateBuffer B");
            }
            bufC = cl.CreateBuffer(context, MemFlags.WriteOnly, byteSize, null, &errCode);
            CheckError(errCode, "CreateBuffer C");
        }

        nint program;
        nint kernel;
        unsafe {
            program = cl.CreateProgramWithSource(context, 1, new[] { KernelSource }, null, &errCode);
            CheckError(errCode, "CreateProgramWithSource");

            errCode = cl.BuildProgram(program, 1, devices, "", null, default);
            if (errCode != (int)ErrorCodes.Success) {
                byte[] log = new byte[4096];
                nuint logLen;
                fixed (byte* logPtr = log) {
                    cl.GetProgramBuildInfo(program, devices[0], ProgramBuildInfo.BuildLog, 4096, logPtr, &logLen);
                }
                Console.WriteLine($"Build error: {System.Text.Encoding.UTF8.GetString(log, 0, (int)logLen)}");
                return;
            }

            kernel = cl.CreateKernel(program, "vector_add", &errCode);
            CheckError(errCode, "CreateKernel");
        }

        unsafe {
            cl.SetKernelArg(kernel, 0, (nuint)sizeof(nint), &bufA);
            cl.SetKernelArg(kernel, 1, (nuint)sizeof(nint), &bufB);
            cl.SetKernelArg(kernel, 2, (nuint)sizeof(nint), &bufC);
            cl.SetKernelArg(kernel, 3, (nuint)sizeof(uint), &n);
        }

        nuint[] globalSize = { (nuint)n };
        nuint[] localSize = { 256 };

        var sw = System.Diagnostics.Stopwatch.StartNew();
        unsafe {
            fixed (nuint* gsPtr = globalSize, lsPtr = localSize) {
                cl.EnqueueNdrangeKernel(queue, kernel, 1, null, gsPtr, lsPtr, 0, null, null);
            }
            cl.Finish(queue);
        }
        sw.Stop();
        Console.WriteLine($"Kernel execution: {sw.ElapsedMilliseconds}ms");

        unsafe {
            fixed (float* ptrC = C) {
                cl.EnqueueReadBuffer(queue, bufC, true, 0, byteSize, ptrC, 0, null, null);
            }
        }

        bool ok = true;
        for (int i = 0; i < 5; i++) {
            float expected = A[i] + B[i];
            Console.WriteLine($"  C[{i}] = {C[i],8:F1} (expected {expected,8:F1})");
            if (Math.Abs(C[i] - expected) > 1e-5) ok = false;
        }

        int idx = n - 1;
        if (Math.Abs(C[idx] - (A[idx] + B[idx])) > 1e-5) ok = false;

        Console.WriteLine(ok ? "\n✓ SUCCESS" : "\n✗ FAIL");

        cl.ReleaseKernel(kernel);
        cl.ReleaseProgram(program);
        cl.ReleaseMemObject(bufA);
        cl.ReleaseMemObject(bufB);
        cl.ReleaseMemObject(bufC);
        cl.ReleaseCommandQueue(queue);
        cl.ReleaseContext(context);
    }

    static unsafe void CheckError(int err, string operation)
    {
        if (err != (int)ErrorCodes.Success) {
            throw new Exception($"OpenCL error in {operation}: {(ErrorCodes)err}");
        }
    }
}
