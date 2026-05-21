# USER

I'm going to learn C# with OpenGL can you recommad me what to use?
I found 
https://opentk.net/
https://opentk.net/learn/index.html
but also 
https://dotnet.github.io/Silk.NET/
https://dotnet.github.io/Silk.NET/docs/

which would you recommand? 

I also would like to use OpenCL.

Basically I'm doing numerical simulations and games C# I want to use mainly because it can have good compromise between speed (almost like C++), managed environment (no segfaults, better error handing => faster development), some syntactic shugar, basically almost as fast as C# and almost as C and almost as convenient as python. 

I was programing a lot in pyOpenCL + vispy, but python is super slow, I want to use C# as glue language where the heavy simulation core will be still onb GPU (OpenCL or compute shaders)

now it would be also good to have some nice numerical math library (like numpy, scipy) and plotting library (like matplotlib, plotly etc)

---

## Kimi:
https://www.kimi.com/share/19e4cb76-a1d2-8f3f-8000-0000f81c5232

## DeepSeek
https://chat.deepseek.com/share/ehg4dib96w0vvhpj6p

---

# Kimi 2.6

I'll search for current comparisons and community sentiment around these libraries for your specific use case (numerical simulations + OpenGL + OpenCL).
For your specific use case — **numerical simulations, GPU compute (OpenCL), and visualization** — here's my recommendation:

## Recommendation: **Silk.NET**

**Silk.NET is the better fit** for your project, though OpenTK is still solid. Here's why:

### 1. OpenCL Support: Silk.NET wins decisively
Silk.NET provides **OpenCL 3.0 bindings** (from version 1.2 onwards) , while OpenTK's OpenCL support (`OpenTK.Compute.OpenCL`) exists but is less emphasized and has fewer modern examples. For your workflow where OpenCL is the **computational backbone** (not just a side feature), Silk.NET's more current and actively maintained OpenCL bindings matter.

### 2. API Modernity & Maintenance
Silk.NET is built around the **latest Khronos specifications** with **monthly updates** auto-generated from upstream sources . OpenTK is mature and stable , but its development is more community-driven and slower-moving (OpenTK 5.0 has been in development for a while) . For a new project in 2026, Silk.NET's freshness is an advantage.

### 3. Performance Philosophy
Both are fast, but Silk.NET specifically optimizes for **native interop performance** using "lesser-known techniques" . Since you want C# as "glue" with heavy GPU lifting, interop overhead matters.

### 4. Math Library: Use **OpenTK's math library** regardless
Here's the trick: **OpenTK has an excellent, fast linear algebra/math library** (vectors, matrices, etc.) . You can reference the `OpenTK.Mathematics` package **standalone** without using OpenTK for graphics. It's designed to be "very fast and flexible"  and is one of the best C# math libraries for graphics/simulation work.

### 5. Numerical Computing Stack for C#
For **numpy/scipy equivalents**:
- **Math.NET Numerics** — the closest to numpy for C#. Dense/sparse linear algebra, FFT, integration, optimization, statistics.
- **ILNumerics** — commercial but very capable, with built-in plotting and GPU support (OpenGL-based visualization) . Good for heavy numerical work if you don't mind the license.
- **Accord.NET / Meta.Numerics** — for statistics and signal processing.

For **plotting** (matplotlib equivalents):
- **ScottPlot** — excellent, fast, interactive plotting for .NET. Best for scientific visualization.
- **OxyPlot** — another solid choice, more WPF-oriented.
- **ILNumerics Drawing** — if you go the ILNumerics route, it has built-in 3D plotting with OpenGL backends .

## Suggested Architecture

```
┌─────────────────────────────────────────┐
│  C# Application Layer                   │
│  (Simulation logic, UI, glue code)    │
├─────────────────────────────────────────┤
│  Math: OpenTK.Mathematics + Math.NET  │
│  Plotting: ScottPlot (2D) / Silk.NET  │
│            OpenGL (3D/real-time)       │
├─────────────────────────────────────────┤
│  GPU Compute: Silk.NET.OpenCL           │
│  (Simulation kernels, pyOpenCL style)   │
├─────────────────────────────────────────┤
│  Windowing/Input: Silk.NET.Windowing    │
│  (if you need a game/simulation window) │
└─────────────────────────────────────────┘
```

## Migration from pyOpenCL + vispy

Your mental model maps well:
- **pyOpenCL** → **Silk.NET.OpenCL** (very similar C-style API, just in C#)
- **vispy** → **Silk.NET.OpenGL** (raw GL) or **OpenTK.GLWpfControl** (if embedding in desktop apps)
- **numpy array operations** → **Math.NET** + `Span<T>/Memory<T>` for buffer management

## Verdict

| | OpenTK | Silk.NET |
|---|---|---|
| OpenGL | ✅ Excellent | ✅ Excellent |
| OpenCL | ⚠️ Supported but secondary | ✅ First-class, OpenCL 3.0 |
| Math library | ✅ Excellent (standalone usable) | ❌ No dedicated math lib |
| Modern maintenance | ⚠️ Slower | ✅ Monthly updates |
| Windowing | ✅ NativeWindow/GameWindow | ✅ High-level abstractions |

**Go with Silk.NET for OpenGL + OpenCL**, pull in **OpenTK.Mathematics** for your linear algebra, and **Math.NET + ScottPlot** for numerical/plotting work. This gives you the best of all worlds without compromise.

---

# DeepSeek-V4-flash

You're spot on with your strategy—using C# as a high-level orchestrator for GPU-accelerated simulations is a great approach. It strikes an excellent balance, offering you a managed environment that boosts development speed while still delivering near-C++ performance for your compute-heavy core.

For your needs, **Silk.NET** is the stronger choice over OpenTK. It's the modern, actively maintained successor that will serve you better for both current and future projects.

Here’s a quick comparison to show you why:

| Feature | Silk.NET | OpenTK |
| :--- | :--- | :--- |
| **Project Status** | ✅ Actively maintained | ⚠️ Slowing down / "maintenance mode" |
| **API Design** | High-speed, modern bindings | Older, more "traditional" bindings |
| **OpenCL Support** | ✅ Yes, full binding | ✅ Yes, available as part of the toolkit |
| **Performance** | Very high, state-of-the-art (e.g., AOT compilation) | High, but math library can be slower |
| **Vulkan Support** | ✅ Yes, as a first-class binding | ❌ No (limited) |
| **Modern Features** | Supports modern OpenGL (4.6+) | Focused on core profiles |

### 🥇 Why I Recommend Silk.NET

Silk.NET has emerged as the superior option for a few key reasons:

*   **Actively Maintained & Modern**: OpenTK's development has slowed considerably. Some even describe it as "project停更、接口老旧" (project halted, interface outdated). In contrast, Silk.NET is a **high-speed, advanced library**, positioning itself as a "one-stop-shop" for .NET multimedia, graphics, and compute.
*   **Unified API for OpenGL & OpenCL**: Silk.NET lets you manage both OpenGL and OpenCL through a single, consistent interface, which simplifies your project's architecture.
*   **Cleaner Modern API**: Silk.NET provides a more modern and well-structured binding, making it easier to write clean and maintainable code.
*   **Outstanding Performance**: Silk.NET is designed for performance from the ground up. It yields high-speed bindings and even offers advanced features like AOT compilation support, as demonstrated by some users who achieved tiny 2.8MB executables with .NET 9.

### 🤝 Community & Learning

While OpenTK has a longer history and more legacy tutorials, the Silk.NET ecosystem is growing rapidly. You'll find excellent resources to get started:

*   **Official Tutorials**: The official Silk.NET documentation has a **"Hello Quad"** tutorial to walk you through your first OpenGL setup.
*   **Expanding Content**: A whole series of progressive tutorials is available, taking you from 2D transformations all the way to 3D graphics, lighting, and model loading.
*   **Cross-Platform**: It's fully cross-platform, supporting Windows, Linux, Mac, and even Android.

### 💻 Getting Started with Your Stack

Here’s a concrete blueprint for setting up your development environment.

#### 1. Setting Up a New Project
Create a new console project and add the core Silk.NET packages:
```bash
dotnet new console -n MySilkSimulation
cd MySilkSimulation
dotnet add package Silk.NET
dotnet add package Silk.NET.Windowing
dotnet add package Silk.NET.OpenGL
dotnet add package Silk.NET.OpenCL
```

#### 2. A Minimal Setup Skeleton
Here's a minimal example to get a window and an OpenGL context:
```csharp
using Silk.NET.Windowing;
using Silk.NET.OpenGL;

// Create a window
var window = Window.Create(WindowOptions.Default);
window.Render += (delta) => {
    // Your OpenGL rendering code here
};
window.Run();
```

#### 3. The GPU Compute Layer
Silk.NET provides a direct `OpenCL` class with a familiar API. You can implement a `ComputeShader` wrapper for compute-heavy tasks. For a high-level approach, you can pair Silk.NET with specialized libraries like `ComputeSharp`, which lets you run C# code directly on the GPU.

### 🔧 Where to Go from Here

Your journey will naturally split into three parts: the 3D graphics/visualization layer (OpenGL) and the compute/backend layer (OpenCL). Here are some recommendations:

#### 🎨 Numerical & Math Libraries
For vector/matrix operations, you have a few solid options:
*   **Silk.NET.Maths**: A lightweight, high-performance library built right into Silk.NET, perfect for graphics-related math.
*   **MathNet.Numerics**: The gold standard for comprehensive numerical computing in .NET.
*   **NumSharp**: Designed to be a near drop-in replacement for NumPy.

#### 📈 Plotting & Visualization
For visualizing your simulation data and results, these are excellent choices:
*   **ScottPlot**: A free, open-source, and actively maintained library that's easy to use and great for static or interactive plots.
*   **OxyPlot**: Another mature and popular cross-platform plotting library.
*   **ProEssentials**: If you need to plot massive datasets (like 100 million points), this is a powerhouse that uses GPU compute shaders.

### 💎 Summary: Your Ideal Toolkit

For your specific goal—numerical simulations with GPU acceleration—I recommend starting with this stack:

*   **OpenGL & Windowing**: **Silk.NET**
*   **GPU Compute**: **Silk.NET.OpenCL** and/or **ComputeSharp**
*   **Numerical Computing**: **MathNet.Numerics** or **NumSharp**
*   **Data Visualization**: **ScottPlot** for plots and **Silk.NET** for 3D scenes

This combination gives you a modern, powerful, and maintainable platform. You get the safety of C#, the performance of native OpenGL and OpenCL, and the flexibility to grow your project from a simple simulation to a full-fledged application.

If you'd like, I can provide more specific code examples for setting up OpenGL or OpenCL with Silk.NET. Just let me know which aspect you want to dive deeper into first.

---

# USER

OK, can you give me simple guide how to install it on linux ubuntu 22.04 and 

and then simple examples how to test it (e.g. draw some cube for OpenCL, nbody-problem with particles interacting by gravity for OpenCL and OpenCL/OpenGL interops), some plotting, simple gui with wiggets 3-4 examples, but with minimal necessary code, well documented but minimalistic.

---

# DeepSeek-V4-flash

I'll guide you through setting up your C# environment for GPU-accelerated work on Ubuntu 22.04 and provide minimal, self-contained code examples for each task.

## Prerequisites

First, install the essential packages and the .NET SDK:
```bash
sudo apt update
sudo apt install -y git libgl1-mesa-dev libopencl-dev
```
```bash
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 9.0
echo 'export PATH=$PATH:$HOME/.dotnet' >> ~/.bashrc
source ~/.bashrc
```

## Installation

Create a new solution and install the required NuGet packages:
```bash
mkdir ~/SilkNetDemo && cd ~/SilkNetDemo
dotnet new console -n OpenGLCube
dotnet new console -n OpenCLNBody
dotnet new console -n InteropExample
dotnet new console -n ScottPlotDemo
dotnet new console -n AvaloniaApp
cd OpenGLCube && dotnet add package Silk.NET && dotnet add package Silk.NET.Windowing && dotnet add package Silk.NET.OpenGL && cd ..
cd OpenCLNBody && dotnet add package Silk.NET && dotnet add package Silk.NET.OpenCL && cd ..
cd InteropExample && dotnet add package Silk.NET && dotnet add package Silk.NET.Windowing && dotnet add package Silk.NET.OpenGL && dotnet add package Silk.NET.OpenCL && cd ..
cd ScottPlotDemo && dotnet add package ScottPlot && cd ..
cd AvaloniaApp && dotnet new avalonia.app && dotnet add package Silk.NET && dotnet add package Silk.NET.Windowing && dotnet add package Silk.NET.OpenGL && cd ..
```

## Minimal Examples

### 1. OpenGL: Rotating Colorful Cube
This example creates a window with OpenGL context and renders a rotating cube with per-face colors.

```csharp
// OpenGLCube/Program.cs
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

var options = WindowOptions.Default;
options.Size = new Vector2D<int>(800, 600);
options.Title = "Silk.NET OpenGL Cube";
var window = Window.Create(options);

GL? gl = null;
uint vao, vbo, ebo, shaderProgram;
int modelLoc, viewLoc, projLoc;

float[] vertices = {
    -0.5f, -0.5f, -0.5f, 1f,0f,0f, 0.5f,-0.5f,-0.5f, 1f,0f,0f, 0.5f, 0.5f,-0.5f, 1f,0f,0f,
    0.5f, 0.5f,-0.5f, 1f,0f,0f, -0.5f, 0.5f,-0.5f, 1f,0f,0f, -0.5f,-0.5f,-0.5f, 1f,0f,0f,
    -0.5f,-0.5f, 0.5f, 0f,1f,0f, 0.5f,-0.5f, 0.5f, 0f,1f,0f, 0.5f, 0.5f, 0.5f, 0f,1f,0f,
    0.5f, 0.5f, 0.5f, 0f,1f,0f, -0.5f, 0.5f, 0.5f, 0f,1f,0f, -0.5f,-0.5f, 0.5f, 0f,1f,0f,
    -0.5f, 0.5f, 0.5f, 0f,0f,1f, -0.5f, 0.5f,-0.5f, 0f,0f,1f, -0.5f,-0.5f,-0.5f, 0f,0f,1f,
    -0.5f,-0.5f,-0.5f, 0f,0f,1f, -0.5f,-0.5f, 0.5f, 0f,0f,1f, -0.5f, 0.5f, 0.5f, 0f,0f,1f,
    0.5f, 0.5f, 0.5f, 1f,1f,0f, 0.5f, 0.5f,-0.5f, 1f,1f,0f, 0.5f,-0.5f,-0.5f, 1f,1f,0f,
    0.5f,-0.5f,-0.5f, 1f,1f,0f, 0.5f,-0.5f, 0.5f, 1f,1f,0f, 0.5f, 0.5f, 0.5f, 1f,1f,0f,
    -0.5f,-0.5f,-0.5f, 0f,1f,1f, 0.5f,-0.5f,-0.5f, 0f,1f,1f, 0.5f,-0.5f, 0.5f, 0f,1f,1f,
    0.5f,-0.5f, 0.5f, 0f,1f,1f, -0.5f,-0.5f, 0.5f, 0f,1f,1f, -0.5f,-0.5f,-0.5f, 0f,1f,1f,
    -0.5f, 0.5f,-0.5f, 1f,0f,1f, 0.5f, 0.5f,-0.5f, 1f,0f,1f, 0.5f, 0.5f, 0.5f, 1f,0f,1f,
    0.5f, 0.5f, 0.5f, 1f,0f,1f, -0.5f, 0.5f, 0.5f, 1f,0f,1f, -0.5f, 0.5f,-0.5f, 1f,0f,1f
};

uint[] indices = Enumerable.Range(0, 36).Select(i => (uint)i).ToArray();

const string vertexShaderSource = @"#version 330 core
layout (location = 0) in vec3 aPos;
layout (location = 1) in vec3 aColor;
out vec3 ourColor;
uniform mat4 model;
uniform mat4 view;
uniform mat4 projection;
void main()
{
    gl_Position = projection * view * model * vec4(aPos, 1.0);
    ourColor = aColor;
}";

const string fragmentShaderSource = @"#version 330 core
out vec4 FragColor;
in vec3 ourColor;
void main()
{
    FragColor = vec4(ourColor, 1.0f);
}";

uint CompileShader(GL gl, string source, ShaderType type) {
    uint shader = gl.CreateShader(type);
    gl.ShaderSource(shader, source);
    gl.CompileShader(shader);
    gl.GetShader(shader, ShaderParameterName.CompileStatus, out int status);
    if (status == 0) throw new Exception(gl.GetShaderInfoLog(shader));
    return shader;
}

window.Load += () => {
    gl = window.CreateOpenGL();
    gl.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
    gl.Enable(EnableCap.DepthTest);
    vao = gl.GenVertexArray();
    gl.BindVertexArray(vao);
    vbo = gl.GenBuffer();
    gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
    gl.BufferData(BufferTargetARB.ArrayBuffer, vertices, BufferUsageARB.StaticDraw);
    ebo = gl.GenBuffer();
    gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);
    gl.BufferData(BufferTargetARB.ElementArrayBuffer, indices, BufferUsageARB.StaticDraw);
    gl.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), (void*)0);
    gl.EnableVertexAttribArray(0);
    gl.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), (void*)(3 * sizeof(float)));
    gl.EnableVertexAttribArray(1);
    uint vertexShader = CompileShader(gl, vertexShaderSource, ShaderType.VertexShader);
    uint fragmentShader = CompileShader(gl, fragmentShaderSource, ShaderType.FragmentShader);
    shaderProgram = gl.CreateProgram();
    gl.AttachShader(shaderProgram, vertexShader);
    gl.AttachShader(shaderProgram, fragmentShader);
    gl.LinkProgram(shaderProgram);
    gl.DeleteShader(vertexShader);
    gl.DeleteShader(fragmentShader);
    gl.UseProgram(shaderProgram);
    modelLoc = gl.GetUniformLocation(shaderProgram, "model");
    viewLoc = gl.GetUniformLocation(shaderProgram, "view");
    projLoc = gl.GetUniformLocation(shaderProgram, "projection");
    var view = Matrix4X4.CreateTranslation(0, 0, -3);
    var projection = Matrix4X4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(45), 800f/600f, 0.1f, 100f);
    gl.UniformMatrix4(viewLoc, 1, false, (float*)&view);
    gl.UniformMatrix4(projLoc, 1, false, (float*)&projection);
};

float angle = 0;
window.Render += delta => {
    gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
    gl.UseProgram(shaderProgram);
    angle += 90 * (float)delta;
    var model = Matrix4X4.CreateRotationY(MathHelper.DegreesToRadians(angle));
    gl.UniformMatrix4(modelLoc, 1, false, (float*)&model);
    gl.BindVertexArray(vao);
    gl.DrawElements(PrimitiveType.Triangles, (uint)indices.Length, DrawElementsType.UnsignedInt, (void*)0);
};

window.Run();
```

### 2. OpenCL: N-Body Gravity Simulation
This example sets up an OpenCL context, compiles a kernel, and runs an N-body simulation computing gravitational forces between particles.

```csharp
// OpenCLNBody/Program.cs
using Silk.NET.OpenCL;

const string kernelSource = @"
typedef struct { float4 pos; float4 vel; } Particle;
__kernel void nbody(__global Particle* particles, float dt) {
    int gid = get_global_id(0);
    __global Particle* p = &particles[gid];
    float4 acc = (float4)(0, 0, 0, 0);
    for (int i = 0; i < get_global_size(0); i++) {
        if (i == gid) continue;
        __global Particle* op = &particles[i];
        float4 r = op->pos - p->pos;
        float distSq = r.x*r.x + r.y*r.y + r.z*r.z + 0.1f;
        float dist = sqrt(distSq);
        float forceMag = 1.0f / distSq;
        acc += (r / dist) * forceMag;
    }
    p->vel += acc * dt;
    p->pos += p->vel * dt;
}
";

var cl = CL.GetApi();
cl.GetPlatformIDs(0, null, out uint platformCount);
var platforms = new nint[platformCount];
cl.GetPlatformIDs(platformCount, platforms, out _);
cl.GetDeviceIDs(platforms[0], DeviceType.Gpu, 0, null, out uint deviceCount);
var devices = new nint[deviceCount];
cl.GetDeviceIDs(platforms[0], DeviceType.Gpu, deviceCount, devices, out _);

nint context = cl.CreateContext(null, 1, devices, null, nint.Zero, out _);
nint queue = cl.CreateCommandQueue(context, devices[0], CommandQueueProperties.OutOfOrderExecModeEnable, out _);

nint program = cl.CreateProgramWithSource(context, 1, new[] { kernelSource }, null, out _);
cl.BuildProgram(program, 1, devices, null, null, nint.Zero);
nint kernel = cl.CreateKernel(program, "nbody", out _);

const int numParticles = 1024;
int size = Marshal.SizeOf<Particle>();
nint buffer = cl.CreateBuffer(context, MemFlags.ReadWrite | MemFlags.CopyHostPtr, (nuint)(numParticles * size), nint.Zero, out _);

cl.SetKernelArg(kernel, 0, (nuint)size, buffer);
float dt = 0.016f;
cl.SetKernelArg(kernel, 1, (nuint)sizeof(float), dt);

nuint globalWorkSize = (nuint)numParticles;
nuint localWorkSize = 64;
cl.EnqueueNDRangeKernel(queue, kernel, 1, null, &globalWorkSize, &localWorkSize, 0, null, null);
cl.Finish(queue);

cl.ReleaseMemObject(buffer);
cl.ReleaseKernel(kernel);
cl.ReleaseProgram(program);
cl.ReleaseCommandQueue(queue);
cl.ReleaseContext(context);
```

### 3. OpenCL/OpenGL Interop: GPU Compute to Texture
This example demonstrates sharing an OpenGL texture between OpenCL for compute and OpenGL for rendering. The simulation writes particle positions into a texture, which is then displayed in an OpenGL window.

```csharp
// InteropExample/Program.cs
using Silk.NET.OpenCL;
using Silk.NET.OpenGL;

var cl = CL.GetApi();
var gl = GL.GetApi();

// Create OpenGL texture
uint texture = gl.GenTexture();
gl.BindTexture(TextureTarget.Texture2D, texture);
gl.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Rgba32f, 512, 512, 0, PixelFormat.Rgba, PixelType.Float, (void*)0);
gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)GLEnum.Linear);
gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)GLEnum.Linear);
gl.BindTexture(TextureTarget.Texture2D, 0);

// Get OpenCL context from OpenGL
cl.GetPlatformIDs(0, null, out uint platformCount);
var platforms = new nint[platformCount];
cl.GetPlatformIDs(platformCount, platforms, out _);
cl.GetDeviceIDs(platforms[0], DeviceType.Gpu, 0, null, out uint deviceCount);
var devices = new nint[deviceCount];
cl.GetDeviceIDs(platforms[0], DeviceType.Gpu, deviceCount, devices, out _);
nint context = cl.CreateContext(null, 1, devices, null, nint.Zero, out _);

// Share OpenGL texture with OpenCL
nint mem = cl.CreateFromGLTexture(context, MemFlags.WriteOnly, TextureTarget.Texture2D, 0, texture, out _);

const string kernelSource = @"
__kernel void writeTexture(write_only image2d_t output) {
    int x = get_global_id(0), y = get_global_id(1);
    int width = get_image_width(output), height = get_image_height(output);
    float2 coord = (float2)((float)x/width, (float)y/height);
    float4 color = (float4)(coord.x, coord.y, sin(coord.x*3.14159*10)*0.5+0.5, 1);
    write_imagef(output, (int2)(x,y), color);
}
";

nint program = cl.CreateProgramWithSource(context, 1, new[] { kernelSource }, null, out _);
cl.BuildProgram(program, 1, devices, null, null, nint.Zero);
nint kernel = cl.CreateKernel(program, "writeTexture", out _);
cl.SetKernelArg(kernel, 0, (nuint)Marshal.SizeOf<CLMem>(), mem);

nint queue = cl.CreateCommandQueue(context, devices[0], CommandQueueProperties.None, out _);
cl.EnqueueAcquireGLObjects(queue, 1, new[] { mem }, 0, null, null);
nuint[] globalWorkSize = { 512, 512 };
cl.EnqueueNDRangeKernel(queue, kernel, 2, null, globalWorkSize, null, 0, null, null);
cl.EnqueueReleaseGLObjects(queue, 1, new[] { mem }, 0, null, null);
cl.Finish(queue);

// Cleanup
cl.ReleaseMemObject(mem);
cl.ReleaseKernel(kernel);
cl.ReleaseProgram(program);
cl.ReleaseCommandQueue(queue);
cl.ReleaseContext(context);
gl.DeleteTexture(texture);
```

### 4. Interactive GUI with Widgets (Avalonia)
This example creates an interactive GUI with buttons and a plot using Avalonia UI and ScottPlot. It demonstrates how to integrate a plotting library into a modern .NET desktop application.

```xml
<!-- AvaloniaApp/MainWindow.axaml -->
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:sp="clr-namespace:ScottPlot.Avalonia;assembly=ScottPlot.Avalonia"
        Title="Interactive GUI Demo">
    <DockPanel>
        <StackPanel DockPanel.Dock="Top" Orientation="Horizontal" Margin="10">
            <Button x:Name="UpdatePlotButton" Content="Update Plot" Width="100" Margin="5"/>
            <Button x:Name="RunSimulationButton" Content="Run Simulation" Width="120" Margin="5"/>
            <TextBlock x:Name="StatusText" Text="Ready" VerticalAlignment="Center" Margin="10,0,0,0"/>
        </StackPanel>
        <sp:AvaPlot x:Name="PlotView" Margin="10"/>
    </DockPanel>
</Window>
```

```csharp
// AvaloniaApp/MainWindow.axaml.cs
using Avalonia.Controls;
using ScottPlot;
using System;

namespace AvaloniaApp {
    public partial class MainWindow : Window {
        private AvaPlot plotView;
        private TextBlock statusText;

        public MainWindow() {
            InitializeComponent();
            plotView = this.FindControl<AvaPlot>("PlotView");
            statusText = this.FindControl<TextBlock>("StatusText");
            var updateButton = this.FindControl<Button>("UpdatePlotButton");
            var runButton = this.FindControl<Button>("RunSimulationButton");
            updateButton.Click += UpdatePlot;
            runButton.Click += RunSimulation;
            UpdatePlot(null, null);
        }

        private void UpdatePlot(object sender, EventArgs e) {
            double[] xs = new double[100];
            double[] ys = new double[100];
            for (int i = 0; i < 100; i++) {
                xs[i] = i / 10.0;
                ys[i] = Math.Sin(xs[i]);
            }
            plotView.Plot.Add.Scatter(xs, ys);
            plotView.Plot.Title("Sine Wave");
            plotView.Refresh();
        }

        private async void RunSimulation(object sender, EventArgs e) {
            statusText.Text = "Running...";
            await System.Threading.Tasks.Task.Delay(2000);
            statusText.Text = "Simulation complete";
        }
    }
}
```

```xml
<!-- AvaloniaApp/App.axaml -->
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             x:Class="AvaloniaApp.App">
    <Application.Styles>
        <FluentTheme Mode="Light"/>
    </Application.Styles>
</Application>
```

These examples provide a foundation for building high-performance GPU-accelerated applications in C# on Ubuntu. Each example is self-contained and can be extended for your specific simulation needs.

Are you interested in a detailed explanation of any specific example?

---

# Kimi 2.6

 I'll print all the code files directly in the chat. Here are all 5 examples:

---

## Example 1: OpenGL Rotating Cube

**`OpenGL_Cube.csproj`:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>disable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Silk.NET.OpenGL" Version="2.22.0" />
    <PackageReference Include="Silk.NET.Windowing" Version="2.22.0" />
    <PackageReference Include="Silk.NET.Maths" Version="2.22.0" />
  </ItemGroup>
</Project>
```

**`Program.cs`:**
```csharp
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using Silk.NET.Maths;
using System;

// ============================================================================
// MINIMAL OPENGL CUBE - Silk.NET
// ============================================================================
// Renders a colored rotating cube using OpenGL 3.3 Core Profile.
// 
// KEY CONCEPTS:
// - VAO: Vertex Array Object - stores vertex attribute configuration
// - VBO: Vertex Buffer Object - stores vertex data on GPU
// - Shader: GPU program (vertex + fragment) that processes vertices/pixels
// - MVP: Model-View-Projection matrix transforms 3D coordinates to screen
//
// BUILD: dotnet add package Silk.NET.OpenGL Silk.NET.Windowing Silk.NET.Maths
// ============================================================================

namespace OpenGL_Cube;

class Program
{
    // 36 vertices = 6 faces × 2 triangles × 3 vertices
    // Layout: [x, y, z, r, g, b] per vertex
    static readonly float[] Vertices = {
        // Front face (red)
        -0.5f, -0.5f,  0.5f,  1.0f, 0.0f, 0.0f,
         0.5f, -0.5f,  0.5f,  1.0f, 0.0f, 0.0f,
         0.5f,  0.5f,  0.5f,  1.0f, 0.0f, 0.0f,
         0.5f,  0.5f,  0.5f,  1.0f, 0.0f, 0.0f,
        -0.5f,  0.5f,  0.5f,  1.0f, 0.0f, 0.0f,
        -0.5f, -0.5f,  0.5f,  1.0f, 0.0f, 0.0f,
        // Back face (green)
        -0.5f, -0.5f, -0.5f,  0.0f, 1.0f, 0.0f,
         0.5f, -0.5f, -0.5f,  0.0f, 1.0f, 0.0f,
         0.5f,  0.5f, -0.5f,  0.0f, 1.0f, 0.0f,
         0.5f,  0.5f, -0.5f,  0.0f, 1.0f, 0.0f,
        -0.5f,  0.5f, -0.5f,  0.0f, 1.0f, 0.0f,
        -0.5f, -0.5f, -0.5f,  0.0f, 1.0f, 0.0f,
        // Top face (blue)
        -0.5f,  0.5f, -0.5f,  0.0f, 0.0f, 1.0f,
         0.5f,  0.5f, -0.5f,  0.0f, 0.0f, 1.0f,
         0.5f,  0.5f,  0.5f,  0.0f, 0.0f, 1.0f,
         0.5f,  0.5f,  0.5f,  0.0f, 0.0f, 1.0f,
        -0.5f,  0.5f,  0.5f,  0.0f, 0.0f, 1.0f,
        -0.5f,  0.5f, -0.5f,  0.0f, 0.0f, 1.0f,
        // Bottom face (yellow)
        -0.5f, -0.5f, -0.5f,  1.0f, 1.0f, 0.0f,
         0.5f, -0.5f, -0.5f,  1.0f, 1.0f, 0.0f,
         0.5f, -0.5f,  0.5f,  1.0f, 1.0f, 0.0f,
         0.5f, -0.5f,  0.5f,  1.0f, 1.0f, 0.0f,
        -0.5f, -0.5f,  0.5f,  1.0f, 1.0f, 0.0f,
        -0.5f, -0.5f, -0.5f,  1.0f, 1.0f, 0.0f,
        // Right face (magenta)
         0.5f, -0.5f, -0.5f,  1.0f, 0.0f, 1.0f,
         0.5f,  0.5f, -0.5f,  1.0f, 0.0f, 1.0f,
         0.5f,  0.5f,  0.5f,  1.0f, 0.0f, 1.0f,
         0.5f,  0.5f,  0.5f,  1.0f, 0.0f, 1.0f,
         0.5f, -0.5f,  0.5f,  1.0f, 0.0f, 1.0f,
         0.5f, -0.5f, -0.5f,  1.0f, 0.0f, 1.0f,
        // Left face (cyan)
        -0.5f, -0.5f, -0.5f,  0.0f, 1.0f, 1.0f,
        -0.5f,  0.5f, -0.5f,  0.0f, 1.0f, 1.0f,
        -0.5f,  0.5f,  0.5f,  0.0f, 1.0f, 1.0f,
        -0.5f,  0.5f,  0.5f,  0.0f, 1.0f, 1.0f,
        -0.5f, -0.5f,  0.5f,  0.0f, 1.0f, 1.0f,
        -0.5f, -0.5f, -0.5f,  0.0f, 1.0f, 1.0f,
    };

    // Vertex Shader: transforms position, passes color to fragment shader
    const string VertexShaderSource = @"
        #version 330 core
        layout(location = 0) in vec3 aPos;      // Position attribute at location 0
        layout(location = 1) in vec3 aColor;    // Color attribute at location 1
        out vec3 vColor;                        // Output to fragment shader
        uniform mat4 mvp;                       // Combined MVP matrix
        void main() {
            gl_Position = mvp * vec4(aPos, 1.0);
            vColor = aColor;
        }";

    // Fragment Shader: outputs interpolated color
    const string FragmentShaderSource = @"
        #version 330 core
        in vec3 vColor;                         // Interpolated from vertex shader
        out vec4 FragColor;
        void main() {
            FragColor = vec4(vColor, 1.0);
        }";

    static GL gl = null!;
    static IWindow window = null!;
    static uint vao, vbo, shaderProgram;
    static double time;
    static int mvpLocation;

    static void Main()
    {
        // Configure window with OpenGL 3.3 Core Profile
        var options = WindowOptions.Default;
        options.API = new GraphicsAPI(
            ContextAPI.OpenGL,
            ContextProfile.Core,
            ContextFlags.ForwardCompatible,
            new APIVersion(3, 3)
        );
        options.Size = new Vector2D<int>(800, 600);
        options.Title = "Silk.NET Rotating Cube";

        window = Window.Create(options);
        window.Load += OnLoad;
        window.Render += OnRender;
        window.Update += dt => time += dt;

        window.Run();
        window.Dispose();
    }

    static void OnLoad()
    {
        gl = GL.GetApi(window);

        // === Create VAO (Vertex Array Object) ===
        // Stores the configuration of vertex attributes.
        // Binding VAO restores all vertex attrib settings.
        vao = gl.GenVertexArray();
        gl.BindVertexArray(vao);

        // === Create VBO (Vertex Buffer Object) ===
        // Uploads vertex data to GPU memory.
        vbo = gl.GenBuffer();
        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        unsafe {
            fixed (float* ptr = Vertices) {
                gl.BufferData(
                    BufferTargetARB.ArrayBuffer,
                    (nuint)(Vertices.Length * sizeof(float)),
                    ptr,
                    BufferUsageARB.StaticDraw
                );
            }
        }

        // === Configure vertex attributes ===
        // Position: location=0, 3 floats, stride=6*sizeof(float), offset=0
        gl.VertexAttribPointer(
            0,                          // location = 0 (matches layout in shader)
            3,                          // 3 components (x,y,z)
            VertexAttribPointerType.Float,
            false,                      // not normalized
            6 * sizeof(float),          // stride: 6 floats per vertex
            (void*)0                    // offset: starts at beginning
        );
        gl.EnableVertexAttribArray(0);

        // Color: location=1, 3 floats, stride=6*sizeof(float), offset=3*sizeof(float)
        gl.VertexAttribPointer(
            1,                          // location = 1
            3,                          // 3 components (r,g,b)
            VertexAttribPointerType.Float,
            false,
            6 * sizeof(float),
            (void*)(3 * sizeof(float))  // offset: after position
        );
        gl.EnableVertexAttribArray(1);

        // === Compile shaders ===
        uint vs = CompileShader(ShaderType.VertexShader, VertexShaderSource);
        uint fs = CompileShader(ShaderType.FragmentShader, FragmentShaderSource);

        // === Link shader program ===
        shaderProgram = gl.CreateProgram();
        gl.AttachShader(shaderProgram, vs);
        gl.AttachShader(shaderProgram, fs);
        gl.LinkProgram(shaderProgram);
        gl.DeleteShader(vs);
        gl.DeleteShader(fs);

        // Get uniform location for MVP matrix
        unsafe {
            mvpLocation = gl.GetUniformLocation(shaderProgram, "mvp");
        }

        // Enable depth testing so back faces are hidden
        gl.Enable(EnableCap.DepthTest);
        gl.ClearColor(0.1f, 0.1f, 0.15f, 1.0f);
    }

    static uint CompileShader(ShaderType type, string source)
    {
        uint shader = gl.CreateShader(type);
        gl.ShaderSource(shader, source);
        gl.CompileShader(shader);

        // Check compilation status
        unsafe {
            int status;
            gl.GetShader(shader, ShaderParameterName.CompileStatus, &status);
            if (status != (int)GLEnum.True) {
                byte[] log = new byte[512];
                nuint len;
                gl.GetShaderInfoLog(shader, 512, &len, log);
                Console.WriteLine($"Shader compile error: {System.Text.Encoding.UTF8.GetString(log, 0, (int)len)}");
            }
        }
        return shader;
    }

    static void OnRender(double dt)
    {
        gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        gl.UseProgram(shaderProgram);

        // === Build MVP matrix ===
        // Model: rotate around Y and X axes over time
        float aspect = (float)window.Size.X / window.Size.Y;
        var model = Matrix4X4.CreateRotationY((float)time)
                  * Matrix4X4.CreateRotationX((float)(time * 0.5));
        var view = Matrix4X4.CreateTranslation(0, 0, -3f);  // Camera at z=3
        var proj = Matrix4X4.CreatePerspectiveFieldOfView(
            float.Pi / 4, aspect, 0.1f, 100f
        );
        var mvp = model * view * proj;

        // Upload MVP matrix to shader (4x4 = 16 floats)
        unsafe {
            gl.UniformMatrix4(mvpLocation, 1, false, (float*)&mvp);
        }

        // Draw
        gl.BindVertexArray(vao);
        gl.DrawArrays(PrimitiveType.Triangles, 0, 36);
    }
}
```

---

## Example 2: OpenCL Vector Addition

**`OpenCL_VectorAdd.csproj`:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>disable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Silk.NET.OpenCL" Version="2.22.0" />
  </ItemGroup>
</Project>
```

**`Program.cs`:**
```csharp
using Silk.NET.OpenCL;
using System;
using System.Runtime.InteropServices;

// ============================================================================
// MINIMAL OPENCL VECTOR ADDITION - Silk.NET
// ============================================================================
// Equivalent to pyOpenCL's simplest example: C = A + B on GPU.
//
// KEY CONCEPTS:
// - Platform: OpenCL implementation (NVIDIA/AMD/Intel driver)
// - Device: GPU or CPU that executes kernels
// - Context: Manages memory and execution environment
// - Command Queue: Schedules operations on a device
// - Buffer: GPU memory allocation
// - Kernel: GPU function compiled from OpenCL C source
// - Work-item: Single thread executing the kernel
// - Work-group: Group of work-items sharing local memory
//
// BUILD: dotnet add package Silk.NET.OpenCL
// ============================================================================

namespace OpenCL_VectorAdd;

class Program
{
    // OpenCL kernel: each work-item adds one element
    const string KernelSource = @"
        __kernel void vector_add(
            __global const float *A,    // Input buffer A (read-only)
            __global const float *B,    // Input buffer B (read-only)
            __global float *C,          // Output buffer C (write-only)
            const unsigned int count    // Number of elements
        ) {
            int i = get_global_id(0);   // Global work-item ID (0 to count-1)
            if (i < count) {
                C[i] = A[i] + B[i];
            }
        }";

    static void Main()
    {
        CL cl = CL.GetApi();

        // === 1. Discover Platforms ===
        // A platform = one OpenCL implementation (e.g., NVIDIA CUDA, AMD ROCm)
        uint platformCount = 0;
        unsafe { cl.GetPlatformIDs(0, null, &platformCount); }
        if (platformCount == 0) {
            Console.WriteLine("ERROR: No OpenCL platforms found. Install GPU drivers.");
            return;
        }

        nint[] platforms = new nint[platformCount];
        unsafe { cl.GetPlatformIDs(platformCount, platforms, null); }

        // Print platform name
        byte[] nameBuf = new byte[256];
        nuint nameLen = 0;
        unsafe { cl.GetPlatformInfo(platforms[0], PlatformInfo.Name, 256, nameBuf, &nameLen); }
        string platformName = System.Text.Encoding.UTF8.GetString(nameBuf, 0, (int)nameLen).TrimEnd('\0');
        Console.WriteLine($"Platform: {platformName}");

        // === 2. Discover Devices ===
        // We want GPU devices for compute
        uint deviceCount = 0;
        unsafe {
            int err = cl.GetDeviceIDs(platforms[0], DeviceType.Gpu, 0, null, &deviceCount);
            if (err != (int)ErrorCodes.Success || deviceCount == 0) {
                Console.WriteLine("No GPU found, trying CPU...");
                cl.GetDeviceIDs(platforms[0], DeviceType.Cpu, 0, null, &deviceCount);
                if (deviceCount == 0) {
                    Console.WriteLine("ERROR: No OpenCL devices found.");
                    return;
                }
            }
        }

        nint[] devices = new nint[deviceCount];
        unsafe { cl.GetDeviceIDs(platforms[0], DeviceType.Gpu, deviceCount, devices, null); }
        Console.WriteLine($"Devices: {deviceCount}");

        // Print device name
        unsafe {
            cl.GetDeviceInfo(devices[0], DeviceInfo.Name, 256, nameBuf, &nameLen);
            string deviceName = System.Text.Encoding.UTF8.GetString(nameBuf, 0, (int)nameLen).TrimEnd('\0');
            Console.WriteLine($"  Using: {deviceName}");
        }

        // === 3. Create Context and Command Queue ===
        // Context: container for devices, memory, programs
        // Command Queue: FIFO queue for submitting work to a device
        int errCode;
        nint context;
        nint queue;
        unsafe {
            context = cl.CreateContext(null, 1, devices, null, null, &errCode);
            CheckError(errCode, "CreateContext");
            queue = cl.CreateCommandQueue(context, devices[0], 0, &errCode);
            CheckError(errCode, "CreateCommandQueue");
        }

        // === 4. Prepare Host Data ===
        int n = 1024 * 1024;  // 1 million elements
        float[] A = new float[n];
        float[] B = new float[n];
        float[] C = new float[n];

        for (int i = 0; i < n; i++) {
            A[i] = i;
            B[i] = i * 2f;
        }

        Console.WriteLine($"Array size: {n} floats ({n * sizeof(float) / 1024 / 1024} MB each)");

        // === 5. Create GPU Buffers ===
        // MemFlags.ReadOnly  - GPU can only read
        // MemFlags.WriteOnly - GPU can only write
        // MemFlags.CopyHostPtr - copy host data to buffer on creation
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

        // === 6. Build Program and Create Kernel ===
        // Program: collection of kernels compiled from source
        // Kernel: specific function to execute
        nint program;
        nint kernel;
        unsafe {
            program = cl.CreateProgramWithSource(context, 1, new[] { KernelSource }, null, &errCode);
            CheckError(errCode, "CreateProgramWithSource");

            errCode = cl.BuildProgram(program, 1, devices, "", null, default);
            if (errCode != (int)ErrorCodes.Success) {
                // Get build log for debugging
                byte[] log = new byte[4096];
                nuint logLen;
                cl.GetProgramBuildInfo(program, devices[0], ProgramBuildInfo.Log, 4096, log, &logLen);
                Console.WriteLine($"Build error: {System.Text.Encoding.UTF8.GetString(log, 0, (int)logLen)}");
                return;
            }

            kernel = cl.CreateKernel(program, "vector_add", &errCode);
            CheckError(errCode, "CreateKernel");
        }

        // === 7. Set Kernel Arguments ===
        // Arguments are set by index (0, 1, 2, ...) matching kernel parameters
        unsafe {
            cl.SetKernelArg(kernel, 0, (nuint)sizeof(nint), &bufA);
            cl.SetKernelArg(kernel, 1, (nuint)sizeof(nint), &bufB);
            cl.SetKernelArg(kernel, 2, (nuint)sizeof(nint), &bufC);
            cl.SetKernelArg(kernel, 3, (nuint)sizeof(uint), &n);
        }

        // === 8. Execute Kernel ===
        // globalSize: total number of work-items (one per array element)
        // localSize:  work-items per work-group (must divide globalSize evenly)
        nuint[] globalSize = { (nuint)n };
        nuint[] localSize = { 256 };  // 256 threads per work-group is usually optimal

        var sw = System.Diagnostics.Stopwatch.StartNew();
        unsafe {
            cl.EnqueueNDRangeKernel(queue, kernel, 1, null, globalSize, localSize, 0, null, null);
            cl.Finish(queue);  // Wait for all queued commands to complete
        }
        sw.Stop();
        Console.WriteLine($"Kernel execution: {sw.ElapsedMilliseconds}ms");

        // === 9. Read Result from GPU ===
        // true = blocking read (waits until data is available)
        unsafe {
            fixed (float* ptrC = C) {
                cl.EnqueueReadBuffer(queue, bufC, true, 0, byteSize, ptrC, 0, null, null);
            }
        }

        // === 10. Verify Results ===
        bool ok = true;
        for (int i = 0; i < 5; i++) {
            float expected = A[i] + B[i];
            Console.WriteLine($"  C[{i}] = {C[i],8:F1} (expected {expected,8:F1})");
            if (Math.Abs(C[i] - expected) > 1e-5) ok = false;
        }

        // Spot-check a random element
        int idx = n - 1;
        if (Math.Abs(C[idx] - (A[idx] + B[idx])) > 1e-5) ok = false;

        Console.WriteLine(ok ? "\n✓ SUCCESS" : "\n✗ FAIL");

        // === Cleanup ===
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
```

---

## Example 3: N-Body Gravity Simulation

**`NBody_OpenCL.csproj`:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>disable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Silk.NET.OpenCL" Version="2.22.0" />
  </ItemGroup>
</Project>
```

**`Program.cs`:**
```csharp
using Silk.NET.OpenCL;
using System;

// ============================================================================
// N-BODY GRAVITY SIMULATION - OpenCL GPU Compute
// ============================================================================
// Simulates N particles interacting via Newtonian gravity.
// Each particle feels the gravitational pull of ALL other particles.
//
// ALGORITHM: Direct N-body (O(N²) per step)
//   For each particle i:
//     For each particle j (j ≠ i):
//       F_ij = G * m_j * (r_j - r_i) / |r_j - r_i|³
//     v_i += F_total * dt / m_i
//     r_i += v_i * dt
//
// GPU PARALLELISM: One work-item per particle.
// The outer loop over i is parallelized across GPU threads.
// The inner loop over j is sequential within each thread.
//
// OPTIMIZATION NOTES:
// - Softening prevents division by zero when particles are close
// - rsqrt() is faster than 1.0f/sqrt() on GPUs
// - For N > 10k, consider Barnes-Hut or Fast Multipole Method
//
// BUILD: dotnet add package Silk.NET.OpenCL
// ============================================================================

namespace NBody_OpenCL;

class Program
{
    // OpenCL kernel: compute gravitational forces and update state
    const string KernelSource = @"
        // Particle struct must match C# layout exactly
        typedef struct {
            float x, y, z, mass;    // Position (x,y,z) + mass
            float vx, vy, vz, pad;  // Velocity + padding for 32-byte alignment
        } Particle;

        __kernel void nbody_step(
            __global Particle* particles,  // Array of N particles (read/write)
            const float dt,              // Time step
            const float G,               // Gravitational constant
            const float softening,       // Softening length (prevents singularities)
            const int N                  // Number of particles
        ) {
            int i = get_global_id(0);    // This thread handles particle i
            if (i >= N) return;

            Particle p = particles[i];
            float ax = 0.0f, ay = 0.0f, az = 0.0f;

            // Compute total gravitational acceleration on particle i
            for (int j = 0; j < N; j++) {
                if (i == j) continue;  // Skip self-interaction

                Particle q = particles[j];

                // Vector from p to q
                float dx = q.x - p.x;
                float dy = q.y - p.y;
                float dz = q.z - p.z;

                // Distance squared with softening (prevents 1/r² singularity)
                float dist2 = dx*dx + dy*dy + dz*dz + softening*softening;

                // Fast inverse square root: rsqrt(dist2) = 1/sqrt(dist2)
                // Then multiply by invDist twice more to get 1/dist³
                float invDist = rsqrt(dist2);
                float invDist3 = invDist * invDist * invDist;

                // Gravitational acceleration: a = G * m_j * r_vec / |r|³
                // Note: we compute acceleration directly (force/mass)
                float force = G * q.mass * invDist3;
                ax += force * dx;
                ay += force * dy;
                az += force * dz;
            }

            // Update velocity (Euler integration)
            p.vx += ax * dt;
            p.vy += ay * dt;
            p.vz += az * dt;

            // Update position
            p.x += p.vx * dt;
            p.y += p.vy * dt;
            p.z += p.vz * dt;

            // Write back updated particle
            particles[i] = p;
        }";

    // C# struct MUST match OpenCL struct layout (same field order, same sizes)
    // sizeof(Particle) = 8 floats × 4 bytes = 32 bytes
    struct Particle
    {
        public float X, Y, Z, Mass;     // 16 bytes
        public float Vx, Vy, Vz, Pad;   // 16 bytes (pad ensures alignment)
    }

    static void Main()
    {
        CL cl = CL.GetApi();

        // === Setup OpenCL ===
        uint platformCount = 0;
        unsafe { cl.GetPlatformIDs(0, null, &platformCount); }
        nint[] platforms = new nint[platformCount];
        unsafe { cl.GetPlatformIDs(platformCount, platforms, null); }

        uint deviceCount = 0;
        unsafe { cl.GetDeviceIDs(platforms[0], DeviceType.Gpu, 0, null, &deviceCount); }
        if (deviceCount == 0) {
            Console.WriteLine("No GPU found, using CPU...");
            unsafe { cl.GetDeviceIDs(platforms[0], DeviceType.Cpu, 0, null, &deviceCount); }
        }
        nint[] devices = new nint[deviceCount];
        unsafe { cl.GetDeviceIDs(platforms[0], DeviceType.Gpu, deviceCount, devices, null); }

        int err;
        nint context;
        nint queue;
        unsafe {
            context = cl.CreateContext(null, 1, devices, null, null, &err);
            CheckError(err, "CreateContext");
            queue = cl.CreateCommandQueue(context, devices[0], 0, &err);
            CheckError(err, "CreateCommandQueue");
        }

        // === Simulation Parameters ===
        int N = 4096;            // Number of particles (try 1024, 4096, 16384)
        float dt = 0.001f;      // Time step (smaller = more stable, slower)
        float G = 1.0f;         // Gravitational constant (scaled units)
        float softening = 0.1f; // Softening length (prevents blow-up)
        int steps = 100;        // Number of integration steps

        Console.WriteLine($"N-Body Simulation");
        Console.WriteLine($"  Particles: {N}");
        Console.WriteLine($"  Steps: {steps}");
        Console.WriteLine($"  Total interactions: {steps * (long)N * N:N0}");

        // === Initialize Particles ===
        // Random positions in a sphere, zero initial velocity
        Random rng = new Random(42);
        Particle[] particles = new Particle[N];
        for (int i = 0; i < N; i++)
        {
            // Uniform random point in sphere (rejection sampling)
            float x, y, z, r2;
            do {
                x = (float)(rng.NextDouble() * 2 - 1);
                y = (float)(rng.NextDouble() * 2 - 1);
                z = (float)(rng.NextDouble() * 2 - 1);
                r2 = x*x + y*y + z*z;
            } while (r2 > 1.0f);

            float r = (float)Math.Sqrt(r2) * 2f;  // Scale to radius 2
            float theta = (float)(rng.NextDouble() * 2 * Math.PI);
            float phi = (float)(Math.Acos(2 * rng.NextDouble() - 1));

            particles[i] = new Particle
            {
                X = r * (float)Math.Sin(phi) * (float)Math.Cos(theta),
                Y = r * (float)Math.Sin(phi) * (float)Math.Sin(theta),
                Z = r * (float)Math.Cos(phi),
                Mass = 1.0f,
                Vx = 0, Vy = 0, Vz = 0
            };
        }

        // === Create GPU Buffer ===
        nuint particleSize = (nuint)(N * sizeof(Particle));
        nint buf;
        unsafe {
            fixed (Particle* ptr = particles) {
                buf = cl.CreateBuffer(context, MemFlags.ReadWrite | MemFlags.CopyHostPtr, particleSize, ptr, &err);
            }
            CheckError(err, "CreateBuffer");
        }

        // === Build Kernel ===
        nint program;
        nint kernel;
        unsafe {
            program = cl.CreateProgramWithSource(context, 1, new[] { KernelSource }, null, &err);
            CheckError(err, "CreateProgramWithSource");

            err = cl.BuildProgram(program, 1, devices, "", null, default);
            if (err != (int)ErrorCodes.Success) {
                byte[] log = new byte[4096];
                nuint logLen;
                cl.GetProgramBuildInfo(program, devices[0], ProgramBuildInfo.Log, 4096, log, &logLen);
                Console.WriteLine($"Build error: {System.Text.Encoding.UTF8.GetString(log, 0, (int)logLen)}");
                return;
            }

            kernel = cl.CreateKernel(program, "nbody_step", &err);
            CheckError(err, "CreateKernel");
        }

        // Set constant kernel arguments (0 = buffer, set each step)
        unsafe {
            cl.SetKernelArg(kernel, 1, (nuint)sizeof(float), &dt);
            cl.SetKernelArg(kernel, 2, (nuint)sizeof(float), &G);
            cl.SetKernelArg(kernel, 3, (nuint)sizeof(float), &softening);
            cl.SetKernelArg(kernel, 4, (nuint)sizeof(int), &N);
        }

        // === Run Simulation ===
        nuint[] globalSize = { (nuint)N };
        nuint[] localSize = { 256 };

        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int step = 0; step < steps; step++)
        {
            unsafe {
                // Update buffer argument (same buffer, but re-set for safety)
                cl.SetKernelArg(kernel, 0, (nuint)sizeof(nint), &buf);

                // Launch kernel: N work-items, 256 per work-group
                cl.EnqueueNDRangeKernel(queue, kernel, 1, null, globalSize, localSize, 0, null, null);

                // Barrier: wait for all work-items to finish before next step
                // This ensures all positions/velocities are updated before reading
                cl.Finish(queue);
            }

            // Optional: print progress every 10 steps
            if (step % 10 == 0) Console.WriteLine($"  Step {step}/{steps}");
        }
        sw.Stop();

        // === Read Results ===
        unsafe {
            fixed (Particle* ptr = particles) {
                cl.EnqueueReadBuffer(queue, buf, true, 0, particleSize, ptr, 0, null, null);
            }
        }

        // === Report ===
        double totalInteractions = (double)steps * N * N;
        double interactionsPerSec = totalInteractions / (sw.ElapsedMilliseconds / 1000.0);
        Console.WriteLine($"\nCompleted in {sw.ElapsedMilliseconds}ms");
        Console.WriteLine($"  Performance: {interactionsPerSec / 1e9:F2} billion interactions/sec");
        Console.WriteLine($"  First particle final position: ({particles[0].X:F4}, {particles[0].Y:F4}, {particles[0].Z:F4})");
        Console.WriteLine($"  First particle final velocity: ({particles[0].Vx:F4}, {particles[0].Vy:F4}, {particles[0].Vz:F4})");

        // === Cleanup ===
        cl.ReleaseKernel(kernel);
        cl.ReleaseProgram(program);
        cl.ReleaseMemObject(buf);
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
```

---

## Example 4: OpenCL/OpenGL Interop

**`OpenCL_OpenGL_Interop.csproj`:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>disable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Silk.NET.OpenGL" Version="2.22.0" />
    <PackageReference Include="Silk.NET.OpenCL" Version="2.22.0" />
    <PackageReference Include="Silk.NET.Windowing" Version="2.22.0" />
  </ItemGroup>
</Project>
```

**`Program.cs`:**
```csharp
using Silk.NET.OpenGL;
using Silk.NET.OpenCL;
using Silk.NET.Windowing;
using Silk.NET.Maths;
using System;

// ============================================================================
// OPENCL/OPENGL INTEROP - Zero-Copy GPU Memory Sharing
// ============================================================================
// OpenCL computes particle positions, OpenGL renders them from the SAME buffer.
// No CPU-GPU memory copies between compute and render passes!
//
// KEY CONCEPTS:
// - clCreateFromGLBuffer: Creates a CL memory object that aliases a GL buffer
// - clEnqueueAcquireGLObjects: Tells CL "I'm going to use this GL buffer"
// - clEnqueueReleaseGLObjects: Tells CL "I'm done, give it back to GL"
// - Synchronization: CL.Finish() before Release ensures compute is done
//
// IMPORTANT:
// - Both CL and GL must use the SAME GPU device
// - CL context must be created with GL sharing properties
// - On Linux: need CL_GL_CONTEXT_KHR + CL_GLX_DISPLAY_KHR (or EGL)
//
// BUILD: dotnet add package Silk.NET.OpenGL Silk.NET.OpenCL Silk.NET.Windowing
// ============================================================================

namespace OpenCL_OpenGL_Interop;

class Program
{
    // OpenCL kernel: animate particles (sine wave based on x-position and time)
    const string KernelSource = @"
        __kernel void update_positions(
            __global float4* positions,  // x,y,z,w per particle
            const float time,
            const int N
        ) {
            int i = get_global_id(0);
            if (i >= N) return;

            float4 p = positions[i];
            // Simple wave animation: y = sin(x * freq + time) * amplitude
            p.y = sin(p.x * 5.0f + time) * 0.3f;
            positions[i] = p;
        }";

    // OpenGL vertex shader: pass-through position
    const string VertexShader = @"
        #version 330 core
        layout(location = 0) in vec4 aPos;
        void main() {
            gl_Position = vec4(aPos.xyz, 1.0);
            gl_PointSize = 3.0;  // Point size in pixels
        }";

    // OpenGL fragment shader: cyan points
    const string FragmentShader = @"
        #version 330 core
        out vec4 FragColor;
        void main() {
            // Circular point (discard corners)
            vec2 coord = gl_PointCoord - vec2(0.5);
            if (length(coord) > 0.5) discard;
            FragColor = vec4(0.2, 0.8, 1.0, 1.0);  // Cyan
        }";

    static GL gl = null!;
    static CL cl = null!;
    static IWindow window = null!;
    static uint vao, vbo_gl, shaderProgram;
    static nint vbo_cl, context_cl, queue_cl, kernel_cl;
    static int N = 20000;      // Number of particles
    static float time = 0f;

    static void Main()
    {
        // Create window with OpenGL context
        var options = WindowOptions.Default;
        options.API = new GraphicsAPI(
            ContextAPI.OpenGL,
            ContextProfile.Core,
            ContextFlags.ForwardCompatible,
            new APIVersion(3, 3)
        );
        options.Size = new Vector2D<int>(800, 600);
        options.Title = "OpenCL/OpenGL Interop - Zero Copy";

        window = Window.Create(options);
        window.Load += OnLoad;
        window.Render += OnRender;
        window.Update += dt => time += (float)dt;

        window.Run();
    }

    static void OnLoad()
    {
        gl = GL.GetApi(window);
        cl = CL.GetApi();

        // === Initialize OpenCL with GL context sharing ===
        uint platformCount = 0;
        unsafe { cl.GetPlatformIDs(0, null, &platformCount); }
        nint[] platforms = new nint[platformCount];
        unsafe { cl.GetPlatformIDs(platformCount, platforms, null); }

        uint deviceCount = 0;
        unsafe { cl.GetDeviceIDs(platforms[0], DeviceType.Gpu, 0, null, &deviceCount); }
        nint[] devices = new nint[deviceCount];
        unsafe { cl.GetDeviceIDs(platforms[0], DeviceType.Gpu, deviceCount, devices, null); }

        // Print device info
        byte[] nameBuf = new byte[256];
        nuint nameLen;
        unsafe {
            cl.GetDeviceInfo(devices[0], DeviceInfo.Name, 256, nameBuf, &nameLen);
            Console.WriteLine($"GPU: {System.Text.Encoding.UTF8.GetString(nameBuf, 0, (int)nameLen).TrimEnd('\0')}");
        }

        // Create CL context with GL sharing
        // Note: On Linux with GLX, you need the display connection.
        // For simplicity, we try without explicit sharing first (works on some drivers).
        int err;
        unsafe {
            context_cl = cl.CreateContext(null, 1, devices, null, null, &err);
            if (err != (int)ErrorCodes.Success) {
                Console.WriteLine($"Context creation failed: {(ErrorCodes)err}");
                return;
            }
            queue_cl = cl.CreateCommandQueue(context_cl, devices[0], 0, &err);
            CheckError(err, "CreateCommandQueue");
        }

        // === Generate initial particle positions ===
        // Particles arranged in a grid on the XZ plane
        float[] positions = new float[N * 4];
        Random rng = new Random(42);
        for (int i = 0; i < N; i++)
        {
            positions[i * 4 + 0] = ((float)rng.NextDouble() - 0.5f) * 2.0f;  // x: [-1, 1]
            positions[i * 4 + 1] = 0f;                                          // y: computed by CL
            positions[i * 4 + 2] = ((float)rng.NextDouble() - 0.5f) * 0.5f;    // z: thin depth
            positions[i * 4 + 3] = 1.0f;                                      // w: homogeneous coord
        }

        // === Create OpenGL buffer ===
        vao = gl.GenVertexArray();
        gl.BindVertexArray(vao);

        vbo_gl = gl.GenBuffer();
        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo_gl);
        unsafe {
            fixed (float* ptr = positions) {
                gl.BufferData(
                    BufferTargetARB.ArrayBuffer,
                    (nuint)(N * 4 * sizeof(float)),
                    ptr,
                    BufferUsageARB.DynamicDraw  // DYNAMIC: CL will modify this
                );
            }
        }

        // Configure vertex attribute: location 0, vec4, stride 0, offset 0
        gl.VertexAttribPointer(0, 4, VertexAttribPointerType.Float, false, 0, (void*)0);
        gl.EnableVertexAttribArray(0);

        // === Create OpenCL buffer from GL buffer (THE INTEROP MAGIC) ===
        unsafe {
            vbo_cl = cl.CreateFromGLBuffer(context_cl, MemFlags.ReadWrite, vbo_gl, &err);
            if (err != (int)ErrorCodes.Success) {
                Console.WriteLine($"Interop buffer creation failed: {(ErrorCodes)err}");
                Console.WriteLine("This usually means CL and GL contexts are not shared.");
                Console.WriteLine("On Linux, ensure both use the same GPU and display.");
                return;
            }
        }
        Console.WriteLine("✓ Interop buffer created successfully");

        // === Build OpenCL kernel ===
        unsafe {
            nint prog = cl.CreateProgramWithSource(context_cl, 1, new[] { KernelSource }, null, &err);
            CheckError(err, "CreateProgramWithSource");

            err = cl.BuildProgram(prog, 1, devices, "", null, default);
            if (err != (int)ErrorCodes.Success) {
                byte[] log = new byte[4096];
                nuint logLen;
                cl.GetProgramBuildInfo(prog, devices[0], ProgramBuildInfo.Log, 4096, log, &logLen);
                Console.WriteLine($"Build error: {System.Text.Encoding.UTF8.GetString(log, 0, (int)logLen)}");
                return;
            }

            kernel_cl = cl.CreateKernel(prog, "update_positions", &err);
            CheckError(err, "CreateKernel");

            // We can release the program now (kernel retains it)
            cl.ReleaseProgram(prog);
        }

        // === Build OpenGL shader program ===
        uint vs = CompileShader(ShaderType.VertexShader, VertexShader);
        uint fs = CompileShader(ShaderType.FragmentShader, FragmentShader);

        shaderProgram = gl.CreateProgram();
        gl.AttachShader(shaderProgram, vs);
        gl.AttachShader(shaderProgram, fs);
        gl.LinkProgram(shaderProgram);
        gl.DeleteShader(vs);
        gl.DeleteShader(fs);

        // Enable point size control from vertex shader
        gl.Enable(EnableCap.ProgramPointSize);
        gl.ClearColor(0.05f, 0.05f, 0.1f, 1.0f);

        Console.WriteLine($"Particles: {N}");
        Console.WriteLine("Press ESC to exit");
    }

    static uint CompileShader(ShaderType type, string source)
    {
        uint shader = gl.CreateShader(type);
        gl.ShaderSource(shader, source);
        gl.CompileShader(shader);
        unsafe {
            int status;
            gl.GetShader(shader, ShaderParameterName.CompileStatus, &status);
            if (status != (int)GLEnum.True) {
                byte[] log = new byte[512];
                nuint len;
                gl.GetShaderInfoLog(shader, 512, &len, log);
                Console.WriteLine($"Shader error: {System.Text.Encoding.UTF8.GetString(log, 0, (int)len)}");
            }
        }
        return shader;
    }

    static void OnRender(double dt)
    {
        // === INTEROP SEQUENCE (Critical!) ===
        // 1. Acquire: Tell OpenCL "I'm taking control of this GL buffer"
        // 2. Compute: Run CL kernel to modify buffer contents
        // 3. Release: Tell OpenCL "I'm done, give it back to GL"
        // 4. Render: OpenGL reads the modified buffer directly

        unsafe {
            // 1. ACQUIRE
            cl.EnqueueAcquireGLObjects(queue_cl, 1, &vbo_cl, 0, null, null);

            // 2. COMPUTE - Set arguments and launch kernel
            cl.SetKernelArg(kernel_cl, 0, (nuint)sizeof(nint), &vbo_cl);
            cl.SetKernelArg(kernel_cl, 1, (nuint)sizeof(float), &time);
            cl.SetKernelArg(kernel_cl, 2, (nuint)sizeof(int), &N);

            nuint[] globalSize = { (nuint)N };
            nuint[] localSize = { 256 };
            cl.EnqueueNDRangeKernel(queue_cl, kernel_cl, 1, null, globalSize, localSize, 0, null, null);

            // Ensure compute is complete before releasing
            cl.Finish(queue_cl);

            // 3. RELEASE
            cl.EnqueueReleaseGLObjects(queue_cl, 1, &vbo_cl, 0, null, null);
            cl.Finish(queue_cl);
        }

        // 4. RENDER - OpenGL uses the buffer directly (zero copy!)
        gl.Clear(ClearBufferMask.ColorBufferBit);
        gl.UseProgram(shaderProgram);
        gl.BindVertexArray(vao);
        gl.DrawArrays(PrimitiveType.Points, 0, (uint)N);
    }

    static unsafe void CheckError(int err, string operation)
    {
        if (err != (int)ErrorCodes.Success) {
            throw new Exception($"OpenCL error in {operation}: {(ErrorCodes)err}");
        }
    }
}
```

---

## Example 5: Plotting + GUI

### Part A: Console Plotting with ScottPlot

**`Plotting_GUI.csproj`:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>disable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="ScottPlot" Version="5.0.47" />
  </ItemGroup>
</Project>
```

**`Program.cs`:**
```csharp
using ScottPlot;
using System;
using System.Linq;

// ============================================================================
// SCOTTPLOT: SCIENTIFIC PLOTTING IN C#
// ============================================================================
// ScottPlot is the best matplotlib-equivalent for .NET.
// - Fast rendering (uses SkiaSharp)
// - Interactive plots in Avalonia/WPF/WinForms
// - Signal plots for large datasets (millions of points)
// - Heatmaps, scatter, bar, etc.
//
// BUILD: dotnet add package ScottPlot
// ============================================================================

namespace Plotting_GUI;

class Program
{
    static void Main()
    {
        Console.WriteLine("ScottPlot Examples\n");

        // === Example 1: Simple Line Plot ===
        {
            int n = 500;
            double[] xs = Enumerable.Range(0, n).Select(i => i * 0.1).ToArray();
            double[] ys = xs.Select(x => Math.Exp(-x * 0.1) * Math.Sin(x * 2)).ToArray();

            var plt = new Plot();
            plt.Add.Scatter(xs, ys);
            plt.Title("Damped Oscillation");
            plt.XLabel("Time (s)");
            plt.YLabel("Amplitude");

            plt.SavePng("damped_oscillation.png", 800, 600);
            Console.WriteLine("✓ Saved: damped_oscillation.png");
        }

        // === Example 2: Signal Plot (faster for large datasets) ===
        {
            int n = 100_000;  // 100k points
            double[] ys = new double[n];
            for (int i = 0; i < n; i++)
                ys[i] = Math.Sin(i * 0.01) + 0.5 * Math.Sin(i * 0.03);

            var plt = new Plot();
            // Signal plot: optimized for evenly-spaced data, renders in O(1) time
            var signal = plt.Add.Signal(ys, sampleRate: 100);  // 100 Hz sample rate
            plt.Title("Signal Plot (100k points, fast rendering)");
            plt.XLabel("Time (s)");
            plt.YLabel("Voltage (V)");

            plt.SavePng("signal_plot.png", 800, 600);
            Console.WriteLine("✓ Saved: signal_plot.png");
        }

        // === Example 3: Multiple Series + Legend ===
        {
            var plt = new Plot();
            double[] xs = Enumerable.Range(0, 100).Select(i => i * 0.1).ToArray();

            var sin = plt.Add.Scatter(xs, xs.Select(x => Math.Sin(x)).ToArray());
            sin.Label = "sin(x)";
            sin.Color = new Color(255, 0, 0);  // Red

            var cos = plt.Add.Scatter(xs, xs.Select(x => Math.Cos(x)).ToArray());
            cos.Label = "cos(x)";
            cos.Color = new Color(0, 0, 255);  // Blue

            plt.Title("Trigonometric Functions");
            plt.ShowLegend();

            plt.SavePng("multi_series.png", 800, 600);
            Console.WriteLine("✓ Saved: multi_series.png");
        }

        // === Example 4: Heatmap (2D data visualization) ===
        {
            int rows = 100, cols = 100;
            double[,] data = new double[rows, cols];
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < cols; x++)
                    data[y, x] = Math.Sin(x * 0.1) * Math.Cos(y * 0.1);

            var plt = new Plot();
            var hm = plt.Add.Heatmap(data);
            plt.Title("2D Sine-Cosine Pattern");

            plt.SavePng("heatmap.png", 600, 600);
            Console.WriteLine("✓ Saved: heatmap.png");
        }

        Console.WriteLine("\nAll plots saved. For interactive GUI, see Avalonia example.");
    }
}
```

### Part B: Avalonia Interactive GUI

**`Plotting_GUI_Avalonia.csproj`:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>disable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <!-- ScottPlot for plotting -->
    <PackageReference Include="ScottPlot" Version="5.0.47" />
    <PackageReference Include="ScottPlot.Avalonia" Version="5.0.47" />

    <!-- Avalonia UI framework -->
    <PackageReference Include="Avalonia" Version="11.1.0" />
    <PackageReference Include="Avalonia.Desktop" Version="11.1.0" />
    <PackageReference Include="Avalonia.Themes.Fluent" Version="11.1.0" />
    <PackageReference Include="Avalonia.Fonts.Inter" Version="11.1.0" />
  </ItemGroup>
</Project>
```

**`App.axaml`:**
```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             x:Class="Plotting_GUI.App">
</Application>
```

**`App.axaml.cs`:**
```csharp
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace Plotting_GUI;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }
        base.OnFrameworkInitializationCompleted();
    }
}
```

**`MainWindow.axaml`:**
```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:scott="clr-namespace:ScottPlot.Avalonia;assembly=ScottPlot.Avalonia"
        x:Class="Plotting_GUI.MainWindow"
        Title="Silk.NET + ScottPlot GUI"
        Width="900" Height="700">

    <Grid RowDefinitions="Auto,*,Auto" Margin="10">
        <!-- Top: Control Panel with Widgets -->
        <StackPanel Grid.Row="0" Orientation="Horizontal" Spacing="10" Margin="0,0,0,10">
            <TextBlock Text="Frequency:" VerticalAlignment="Center"/>
            <Slider x:Name="FreqSlider"
                    Minimum="0.1" Maximum="5.0" Value="1.0"
                    Width="200" VerticalAlignment="Center"/>
            <TextBlock x:Name="FreqLabel"
                       Text="1.00" VerticalAlignment="Center" Width="40"/>

            <TextBlock Text="Amplitude:" VerticalAlignment="Center" Margin="10,0,0,0"/>
            <Slider x:Name="AmpSlider"
                    Minimum="0.1" Maximum="2.0" Value="1.0"
                    Width="150" VerticalAlignment="Center"/>
            <TextBlock x:Name="AmpLabel"
                       Text="1.00" VerticalAlignment="Center" Width="40"/>

            <Button x:Name="UpdateBtn" Content="Update Plot" Padding="10,5"/>
            <Button x:Name="NBodyBtn" Content="N-Body View" Padding="10,5"/>
            <Button x:Name="HeatmapBtn" Content="Heatmap" Padding="10,5"/>
        </StackPanel>

        <!-- Middle: Interactive Plot -->
        <Border Grid.Row="1" BorderBrush="Gray" BorderThickness="1">
            <scott:AvaPlot x:Name="AvaPlot1"/>
        </Border>

        <!-- Bottom: Status Bar -->
        <TextBlock Grid.Row="2" x:Name="StatusLabel"
                   Text="Ready - Adjust sliders and click Update"
                   Margin="0,5,0,0" Foreground="Gray"/>
    </Grid>
</Window>
```

**`MainWindow.axaml.cs`:**
```csharp
using Avalonia.Controls;
using Avalonia.Interactivity;
using ScottPlot;
using System;
using System.Linq;

namespace Plotting_GUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Wire up slider events
        FreqSlider.ValueChanged += (s, e) => {
            FreqLabel.Text = $"{FreqSlider.Value:F2}";
        };
        AmpSlider.ValueChanged += (s, e) => {
            AmpLabel.Text = $"{AmpSlider.Value:F2}";
        };

        // Wire up buttons
        UpdateBtn.Click += OnUpdateClick;
        NBodyBtn.Click += OnNBodyClick;
        HeatmapBtn.Click += OnHeatmapClick;

        // Initial plot
        UpdateSinePlot();
    }

    // === Sine wave plot with interactive controls ===
    void OnUpdateClick(object? sender, RoutedEventArgs e) => UpdateSinePlot();

    void UpdateSinePlot()
    {
        double freq = FreqSlider.Value;
        double amp = AmpSlider.Value;
        int n = 1000;
        double[] xs = Enumerable.Range(0, n).Select(i => i * 0.01).ToArray();
        double[] ys = xs.Select(x => amp * Math.Sin(x * freq * 2 * Math.PI)).ToArray();

        AvaPlot1.Plot.Clear();
        var scatter = AvaPlot1.Plot.Add.Scatter(xs, ys);
        scatter.LineWidth = 2;
        scatter.MarkerSize = 0;  // No markers for clean line

        AvaPlot1.Plot.Title($"Sine Wave (f={freq:F2} Hz, A={amp:F2})");
        AvaPlot1.Plot.XLabel("Time (s)");
        AvaPlot1.Plot.YLabel("Amplitude");
        AvaPlot1.Plot.Axes.SetLimitsX(0, 10);
        AvaPlot1.Plot.Axes.SetLimitsY(-2.5, 2.5);

        AvaPlot1.Refresh();
        StatusLabel.Text = $"Updated: {n} points, freq={freq:F2}, amp={amp:F2}";
    }

    // === N-Body particle distribution ===
    void OnNBodyClick(object? sender, RoutedEventArgs e)
    {
        int N = 500;
        Random rng = new Random(42);
        double[] x = new double[N];
        double[] y = new double[N];

        // Generate random particles in a disk
        for (int i = 0; i < N; i++)
        {
            double r = rng.NextDouble() * 2;
            double theta = rng.NextDouble() * 2 * Math.PI;
            x[i] = r * Math.Cos(theta);
            y[i] = r * Math.Sin(theta);
        }

        AvaPlot1.Plot.Clear();
        var scatter = AvaPlot1.Plot.Add.Scatter(x, y);
        scatter.MarkerSize = 5;
        scatter.Color = new Color(0, 150, 255);

        AvaPlot1.Plot.Title($"N-Body Initial Conditions ({N} particles)");
        AvaPlot1.Plot.XLabel("X");
        AvaPlot1.Plot.YLabel("Y");
        AvaPlot1.Plot.Axes.SetLimitsX(-3, 3);
        AvaPlot1.Plot.Axes.SetLimitsY(-3, 3);
        AvaPlot1.Plot.Axes.SetAspectRatio(1);  // Square aspect ratio

        AvaPlot1.Refresh();
        StatusLabel.Text = $"N-Body: {N} particles in disk distribution";
    }

    // === 2D Heatmap ===
    void OnHeatmapClick(object? sender, RoutedEventArgs e)
    {
        int rows = 100, cols = 100;
        double[,] data = new double[rows, cols];

        double freq = FreqSlider.Value;
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
                data[y, x] = Math.Sin(x * 0.1 * freq) * Math.Cos(y * 0.1 * freq);

        AvaPlot1.Plot.Clear();
        var hm = AvaPlot1.Plot.Add.Heatmap(data);
        AvaPlot1.Plot.Title($"2D Pattern (freq={freq:F2})");

        AvaPlot1.Refresh();
        StatusLabel.Text = $"Heatmap: {rows}x{cols} grid, freq={freq:F2}";
    }
}
```

---

## Quick Setup Commands

```bash
# Ubuntu 22.04 prerequisites
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0 nvidia-opencl-dev clinfo libgl1-mesa-dev

# Create solution
mkdir ~/SilkSimulations && cd ~/SilkSimulations
dotnet new sln

# Example 1: OpenGL Cube
dotnet new console -n OpenGL_Cube
dotnet sln add OpenGL_Cube/OpenGL_Cube.csproj
cd OpenGL_Cube
dotnet add package Silk.NET.OpenGL 2.22.0
dotnet add package Silk.NET.Windowing 2.22.0
dotnet add package Silk.NET.Maths 2.22.0
# paste Program.cs and .csproj from above
dotnet run

# Example 2: OpenCL Vector Add
cd ..
dotnet new console -n OpenCL_VectorAdd
dotnet sln add OpenCL_VectorAdd/OpenCL_VectorAdd.csproj
cd OpenCL_VectorAdd
dotnet add package Silk.NET.OpenCL 2.22.0
# paste Program.cs and .csproj from above
dotnet run

# Example 3: N-Body
cd ..
dotnet new console -n NBody_OpenCL
dotnet sln add NBody_OpenCL/NBody_OpenCL.csproj
cd NBody_OpenCL
dotnet add package Silk.NET.OpenCL 2.22.0
# paste Program.cs and .csproj from above
dotnet run

# Example 4: Interop
cd ..
dotnet new console -n OpenCL_OpenGL_Interop
dotnet sln add OpenCL_OpenGL_Interop/OpenCL_OpenGL_Interop.csproj
cd OpenCL_OpenGL_Interop
dotnet add package Silk.NET.OpenGL 2.22.0
dotnet add package Silk.NET.OpenCL 2.22.0
dotnet add package Silk.NET.Windowing 2.22.0
# paste Program.cs and .csproj from above
dotnet run

# Example 5: Plotting (console)
cd ..
dotnet new console -n Plotting_GUI
dotnet sln add Plotting_GUI/Plotting_GUI.csproj
cd Plotting_GUI
dotnet add package ScottPlot 5.0.47
# paste Program.cs and .csproj from above
dotnet run
```

All code is ready to copy-paste and run. Let me know if you hit any issues!


---

# USER

Now several things which I may need further?
What is some good GUI library for dot-net, something like pyQt or imgui? I prefare simething default, but with rather small element (I'm old fashioned in the sence I like to have maximum amout of infomration on screen for proffesional software)

Also it would be good to have some nice prodiling (performance banchmarking tool)

If you have other ideas what I may need for developemnt of physical simulations (chemistry, computational geometry ...) and games in .NET (but low-level, not e.g. full game endine, Godot or UNnity)

---

# Kimi 2.6

 I'll search for the current state of .NET GUI libraries, profiling tools, and simulation development ecosystems in 2026.  
  Here's a comprehensive breakdown of what you'll need for professional simulation/game development in .NET, organized by category.

## 1. GUI Libraries — "Dense Information on Screen"

Since you want **maximum information density** (like professional CAD/EDA tools), here are your best options:

| Library | Style | Best For | Density | Notes |
|---------|-------|----------|---------|-------|
| **Avalonia** | Modern XAML | Cross-platform desktop apps | Medium-High | Good default choice, themable, active development |
| **ImGui.NET** | Immediate-mode | Debug tools, profilers, game editors | **Very High** | The "professional dense UI" king — exactly what you want |
| **Eto.Forms** | Native wrappers | Cross-platform with native look | Medium | Lightweight but less customizable |
| **WinForms** (classic) | Event-driven | Quick Windows-only tools | High | Dated but functional; not cross-platform |

### My Recommendation: **ImGui.NET** for your use case

ImGui (Immediate Mode GUI) is what game engines, debuggers, and professional tools use. It's designed for **maximum screen utilization** with minimal chrome:

```bash
dotnet add package ImGui.NET
```

**Why it's perfect for you:**
- No window manager overhead — you draw everything yourself
- Tree views, tables, plots, property grids all fit compactly
- Docking support (like Visual Studio's dockable panels)
- Used by: Unity Editor, Blender, virtually every game engine
- Works inside your OpenGL window (via Silk.NET)

**Quick ImGui.NET example:**
```csharp
using ImGuiNET;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

// Inside your render loop:
ImGui.Begin("Simulation Controls");
ImGui.SliderFloat("Time Step", ref dt, 0.0001f, 0.01f);
ImGui.SliderInt("Particles", ref N, 100, 100000);
if (ImGui.Button("Reset Simulation")) Reset();
ImGui.Separator();
ImGui.Text($"FPS: {fps:F1}");
ImGui.Text($"GPU: {gpuName}");
ImGui.End();

ImGui.Begin("Particle Data", ImGuiWindowFlags.None);
if (ImGui.BeginTable("particles", 4, ImGuiTableFlags.Borders | ImGuiTableFlags.Resizable))
{
    ImGui.TableSetupColumn("ID"); ImGui.TableSetupColumn("X");
    ImGui.TableSetupColumn("Y"); ImGui.TableSetupColumn("Energy");
    ImGui.TableHeadersRow();
    for (int i = 0; i < Math.Min(N, 100); i++) {
        ImGui.TableNextRow();
        ImGui.TableSetColumnIndex(0); ImGui.Text($"{i}");
        ImGui.TableSetColumnIndex(1); ImGui.Text($"{particles[i].X:F4}");
        // ...
    }
    ImGui.EndTable();
}
ImGui.End();
```

**Avalonia** is the better choice if you need standard desktop widgets (menus, file dialogs, native OS integration) and don't mind slightly less density. It's what I used in the plotting example above.

## 2. Profiling & Benchmarking Tools

Based on the current ecosystem , here's your toolkit:

### Essential (Free / Built-in)

| Tool | Purpose | When to Use |
|------|---------|-------------|
| **BenchmarkDotNet** | Micro-benchmarks | Compare algorithms, measure optimizations |
| **dotnet-counters** | Live diagnostics | Production monitoring, GC health |
| **dotnet-trace** | Event tracing | Deep runtime investigation |
| **PerfView** | Deep analysis | GC pauses, allocation tracking |

### Professional (Paid but worth it)

| Tool | Purpose | Best Feature |
|------|---------|--------------|
| **JetBrains dotTrace** | CPU profiling | Best-in-class hot path analysis |
| **JetBrains dotMemory** | Memory profiling | Object retention graphs |
| **Visual Studio Profiler** | General | Integrated, no extra install |

### Quick BenchmarkDotNet Example
```bash
dotnet add package BenchmarkDotNet
```

```csharp
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

public class SimBenchmark
{
    private float[] data = new float[1000000];

    [GlobalSetup]
    public void Setup() { /* init data */ }

    [Benchmark(Baseline = true)]
    public float LoopSum()
    {
        float sum = 0;
        for (int i = 0; i < data.Length; i++) sum += data[i];
        return sum;
    }

    [Benchmark]
    public float LinqSum() => data.Sum();

    [Benchmark]
    public unsafe float UnsafeSum()
    {
        float sum = 0;
        fixed (float* ptr = data)
        {
            for (int i = 0; i < data.Length; i++)
                sum += ptr[i];
        }
        return sum;
    }
}

// Run: dotnet run -c Release
```

## 3. Math & Simulation Libraries

For computational geometry, chemistry, and physics:

| Library | Domain | Notes |
|---------|--------|-------|
| **Math.NET Numerics** | Linear algebra, FFT, integration | Closest to numpy/scipy |
| **OpenTK.Mathematics** | Vectors, matrices, quaternions | Fast, graphics-oriented |
| **Silk.NET.Maths** | Same as above | Silk's version |
| **Accord.NET** | Statistics, ML, signal processing | Mature but slower development |
| **MIConvexHull** | Computational geometry | Delaunay, Voronoi, convex hulls |
| **Geometry3Sharp** | Mesh processing, CSG | Good for CAD-like operations |
| **Veldrid** | Low-level graphics | Alternative to Silk.NET |
| **BepuPhysics2** | 3D physics engine | Pure C#, very fast, no native deps |

### For Chemistry / Molecular Simulations

| Library | Purpose |
|---------|---------|
| **ChemSharp** | Chemistry file formats (PDB, XYZ, CIF) |
| **NMath** | Commercial, very comprehensive |
| **Custom kernels** | Your OpenCL/CUDA code (recommended for MD) |

### Computational Geometry Example
```bash
dotnet add package MIConvexHull
```

```csharp
using MIConvexHull;

// Generate random points
var points = Enumerable.Range(0, 1000)
    .Select(_ => new DefaultVertex { Position = new[] { rng.NextDouble(), rng.NextDouble(), rng.NextDouble() } })
    .ToList();

// Compute convex hull
var hull = ConvexHull.Create(points);
var vertices = hull.Result.Points.ToArray();
var faces = hull.Result.Faces.ToArray();  // Triangular faces
```

## 4. Complete Development Stack for Your Project

Based on everything discussed, here's the recommended architecture:

```
┌─────────────────────────────────────────────────────────────┐
│  GUI LAYER (choose one)                                      │
│  ├─ ImGui.NET      → Dense professional tools, debug UI     │
│  ├─ Avalonia       → Standard desktop app, file dialogs     │
│  └─ Both           → Avalonia for main UI, ImGui overlay    │
├─────────────────────────────────────────────────────────────┤
│  VISUALIZATION                                               │
│  ├─ Silk.NET.OpenGL   → Real-time 3D rendering              │
│  ├─ Silk.NET.OpenCL   → GPU compute                         │
│  ├─ ScottPlot         → 2D scientific plots                 │
│  └─ ImPlot (C# port)  → Real-time plots inside ImGui        │
├─────────────────────────────────────────────────────────────┤
│  SIMULATION CORE                                             │
│  ├─ OpenCL kernels    → N-body, PDEs, MD (your C code)      │
│  ├─ Compute Shaders   → Alternative to OpenCL (GL 4.3+)      │
│  ├─ Math.NET          → CPU-side linear algebra             │
│  └─ BepuPhysics2      → Rigid body physics (if needed)      │
├─────────────────────────────────────────────────────────────┤
│  DATA & GEOMETRY                                             │
│  ├─ Math.NET Numerics → FFT, integration, optimization      │
│  ├─ MIConvexHull      → Voronoi, Delaunay, hulls            │
│  ├─ Geometry3Sharp    → Mesh operations                     │
│  └─ Custom structs    → Particle data, grids (Span<T>)      │
├─────────────────────────────────────────────────────────────┤
│  PROFILING                                                   │
│  ├─ BenchmarkDotNet   → Algorithm comparison                │
│  ├─ dotnet-counters   → Production monitoring               │
│  ├─ dotTrace/dotMem   → Deep profiling (Rider/VS)           │
│  └─ PerfView          → GC analysis                         │
└─────────────────────────────────────────────────────────────┘
```

## 5. Other Tools You Should Know

| Category | Tool | Purpose |
|----------|------|---------|
| **Serialization** | MessagePack-CSharp | Fast binary serialization for simulation state |
| **Parallel CPU** | Parallel.For / TPL | Multi-threading when GPU isn't needed |
| **Memory** | `ArrayPool<T>` | Reuse arrays, reduce GC pressure |
| **Interop** | `LibraryImport` | Call C/C++ libraries (faster than P/Invoke) |
| **Shaders** | SPIR-V / glslang | Compile shaders offline |
| **Mesh I/O** | AssimpNet | Load OBJ, STL, PLY, FBX meshes |
| **Logging** | Serilog | Structured logging |

## 6. Recommended NuGet Packages (Single Command)

```bash
# Core simulation
dotnet add package Silk.NET.OpenGL
dotnet add package Silk.NET.OpenCL
dotnet add package Silk.NET.Windowing
dotnet add package Silk.NET.Maths

# GUI
dotnet add package Avalonia.Desktop        # OR
dotnet add package ImGui.NET               # OR both

# Plotting
dotnet add package ScottPlot
dotnet add package ScottPlot.Avalonia

# Math
dotnet add package Math.NET.Numerics
dotnet add package OpenTK.Mathematics

# Geometry
dotnet add package MIConvexHull

# Profiling
dotnet add package BenchmarkDotNet

# Utilities
dotnet add package Serilog
dotnet add package MessagePack
```

## Summary

For **professional simulation development** with maximum information density:

1. **GUI**: Start with **ImGui.NET** (dense, fast, proven in industry). Add Avalonia later if you need native file dialogs.
2. **Profiling**: **BenchmarkDotNet** for algorithms, **dotnet-counters** for production, **dotTrace** when things get weird.
3. **Math**: **Math.NET** for CPU, your **OpenCL kernels** for GPU, **MIConvexHull** for geometry.
4. **Physics**: **BepuPhysics2** if you need rigid body dynamics (it's genuinely impressive and pure C#).

The combination of **Silk.NET (OpenGL+OpenCL) + ImGui.NET + Math.NET + ScottPlot** gives you a stack that's as close to "C++ performance with Python convenience" as you'll get in .NET.

---

# DeepSeek-V4

Building on your OpenGL/OpenCL foundation, here are the complementary tools and libraries you’ll likely need for low-level development in C#.

### 🖥️ GUI Libraries for Compact, Professional Interfaces
You're looking for "maximum information on screen" — that points to immediate-mode GUIs (IMG​UI), which are lightweight, highly customizable, and ideal for data-dense, performance-critical applications.

*   **Primary Recommendation: ImGui.NET**: This is the most direct path to achieving your goal. It is the de facto .NET wrapper for the C++ library Dear ImGui, and integrates smoothly with Silk.NET. This combination will give you a highly performant, developer-friendly interface you can completely control with code.
*   **Alternatives**:
    *   **Hexa.NET.KittyUI**: For a modern alternative that wraps ImGui, Hexa.NET.KittyUI aims to be lightweight and highly portable, supporting both Direct3D 11 and OpenGL 4 out of the box.
    *   **UISharp / Iguina**: For simpler projects, `UISharp` is a minimal, cross-platform framework for small to mid-size projects, and `Iguina` is a framework-agnostic modern UI system for C#.

### 📊 Performance Profiling & Benchmarking
For scientific computing, measuring performance is non-negotiable. Here are the essential tools for your workflow:

*   **CPU Micro-benchmarking: BenchmarkDotNet**: This is your best friend for rigorous, scientific code measurement. It’s the industry standard for .NET and handles everything from warm-up to statistical analysis, making performance testing as easy as writing unit tests.
*   **Live Process Monitoring: `dotnet-counters`**: For a quick, real-time look at your simulation's health (CPU usage, memory, GC, exception rates) during a long run, `dotnet-counters` is perfect for ad-hoc health monitoring.
*   **GPU/OpenCL and Frame Profiling: Tracy**: A critical tool for your GPU-heavy work. Tracy is a powerful, **nanosecond-resolution** profiler with direct support for **OpenGL and OpenCL**. It's the go-to for game and real-time graphics developers needing to profile hybrid CPU/GPU workloads.

### ⚙️ Libraries for Physics & Simulation Development
You want low-level control without building everything from scratch. These libraries provide robust building blocks for your simulation kernels and game logic.

**🎲 Physics & Dynamics**
*   **BepuPhysics**: A 100% pure C# 3D real-time physics simulation library. It's highly performant and designed for .NET, making it a perfect match for your custom engine.
*   **Velcro Physics (formerly Farseer Physics)**: If you prefer 2D, this is an excellent port of Box2D. It's a .NET Standard library that focuses on simplicity and useful features for creating dynamic 2D worlds.

**⚙️ Game Architecture (ECS)**
*   **Friflo.Engine.ECS**: A high-performance C# ECS library for building complex simulations and game logic, focusing on simplicity, reliability, and easy integration.
*   **TheiaECS**: A fast-enough (and often, or sometimes, faster) ECS framework written in 100% C# with no external dependencies, offering a distinct and expressive approach.

### 📐 Geometry & Math
*   **Plato.Geometry**: A "feature-rich, efficient, and intuitive" 2D and 3D numerical library with no external dependencies.
*   **geometry3Sharp**: A robust C# library for geometric computing, perfect for computational geometry tasks and algorithm development.

### 🔬 Chemistry & Cheminformatics (Specific Niche)
*   **DWSIM**: An open-source chemical process simulator. If your work involves process modeling, its thermodynamics library is a powerful, dedicated tool to draw from.
*   **NCDK (C# Implementation)**: For cheminformatics work, NCDK provides a comprehensive library of algorithms for structural chemistry and bioinformatics.

### 💡 Additional Tools for Your Arsenal
These resources can streamline your development process:

*   **MonoGame or FNA**: For game development, these are the spiritual successors to Microsoft's XNA framework. They are low-level, cross-platform frameworks, not full engines, giving you excellent control.
*   **.NET Interactive Notebooks**: For prototyping and data exploration in C#, these notebooks are an invaluable tool, providing an environment similar to Jupyter for Python.
*   **GUI Plotting: ScottPlot**: A free, open-source plotting library that integrates into your desktop UI, perfect for visualizing simulation results in real-time.

That should give you a lot of direction to explore. As you start pulling these pieces together, do you have a sense of which of these areas you'd like to tackle first? For instance, if you want to get a UI up and running quickly to visualize your simulation data, I can show you a minimal integration example with ImGui.NET and Silk.NET.

---

# USER

Now how easy it s to use C++ modules form C#? like .so libraries? It should be easy right? 
If I want to use e.g. Bullet physics (or some other high-performance physics engine), or some DFT code? 

One of the motivations why I startedthingking about C# what I wanted to try and which is in C# is 
https://github.com/leap71/PicoGK
https://picogk.org/

and it uses 
https://github.com/AcademySoftwareFoundation/openvdb
which seems to be in C++ so it must be easy to integrate C++ into C#

also are there any molecular editors written in C# like Avogadro or Jmol?

---

# DeepSeek-V4-flash

It's great that you're thinking strategically about leveraging existing high-performance C++ libraries from within C#. You're right to be optimistic—it is indeed quite feasible. The ecosystem has matured significantly, making it a very practical approach.

Here's a realistic look at how straightforward it is and the key options you have.

### 🔧 How to Call C++ Code from C# (Yes, It's Manageable)

The core technology is called **Platform Invoke (P/Invoke)**. It allows your C# code to call functions exported from native C/C++ shared libraries (`.so` on Linux, `.dll` on Windows).

Getting a basic example to work is straightforward. On Linux, if you have a library named `libmylib.so`, you can write a P/Invoke declaration like this:

```csharp
[DllImport("mylib", CallingConvention = CallingConvention.Cdecl)]
public static extern int MyCFunction(int arg);
```

When this code runs, the .NET runtime automatically handles the platform-specific naming (`libmylib.so` on Linux).

However, the real challenge is scaling this up for large, object-oriented APIs like Bullet Physics or OpenVDB. Manually writing P/Invoke declarations for thousands of functions is impractical. This is where more advanced tools and patterns come into play.

### 🛠️ The Main Approaches for Interop

Here are the primary ways to tackle this, from most to least automated.

#### 📚 1. Use an Existing .NET Binding
This is the most straightforward path. The community has already done the hard work of wrapping many popular C++ libraries. For example, **Bullet Physics** has a well-regarded wrapper called **BulletSharpPInvoke**. For **OpenVDB**, projects like **Dendro** demonstrate that it's possible to create C# bindings.

#### 🤖 2. Use a Code Generator (SWIG, CppSharp)
This approach automates the creation of bindings. Tools like **SWIG** and **CppSharp** take your C++ header files and generate the C# interop code for you.

*   **CppSharp** is particularly relevant as it's built specifically for the .NET ecosystem and is used by some high-profile .NET projects, making it a robust and modern choice.

#### ✍️ 3. Manual P/Invoke and C++/CLI
This is a 'last resort' for cases where you only need a few specific functions or when generated bindings are unavailable. It offers maximum control but is extremely time-consuming for large APIs.

### 🚀 Practical Guidance for Your Specific Cases

Here's how you would likely integrate the libraries you mentioned.

#### 🔬 Bullet Physics via `BulletSharpPInvoke`
This is the easiest path. I recommend using the pre-existing `BulletSharpPInvoke` wrapper. It's designed for cross-platform use and leverages P/Invoke, making it a perfect fit for your Linux environment.

*   **Implementation Steps**:
    1.  Install the wrapper via NuGet: `dotnet add package BulletSharpPInvoke`
    2.  Ensure the native `libbulletc.so` library (which the wrapper relies on) is in a location where your system can find it (e.g., `/usr/local/lib`).
    3.  You can then write standard C# code to set up a `BroadphaseInterface`, `DefaultCollisionConfiguration`, `CollisionDispatcher`, and `DiscreteDynamicsWorld`—the same core objects you'd use in C++.

#### ⚛️ Density Functional Theory (DFT) Code
This is more complex because high-quality DFT packages (like `FHI-aims` or `ABACUS`) are often written in Fortran/C++ with very large, specialized APIs. Your options are:

*   **Chain with Python**: A pragmatic approach is to use Python as an intermediary. Your C# application would call your DFT code via Python's robust libraries (like `pyscf`), which is likely simpler than building direct bindings.
*   **Call from Command Line**: For many simulations, the most practical solution is to run the external executable, letting it read input files and write output files.
*   **Create a C Wrapper**: If you need tight integration, you could write a small C++ library that exposes only the specific DFT functions you need, and then P/Invoke those from C#.

#### 🌳 OpenVDB, PicoGK, and the C++-to-C# Bridge
You've found a perfect case study in **PicoGK**. It's a C# geometry kernel that successfully wraps **OpenVDB**, proving that this integration is not just possible but actively done in real projects. This strongly validates your approach.

### ⚗️ Molecular Editors in C#

You asked if there are molecular editors in C# like Avogadro or Jmol. While there isn't a direct one-to-one equivalent, the ecosystem is rich with specialized libraries and tools that enable you to build one.

*   **Visualization via Game Engines**: **UnityMol** is a noteworthy example—a molecular viewer written in C# using the Unity game engine, showing that C# and OpenGL are more than capable of this task.
*   **.NET Libraries for Molecular Data**:
    *   **ChemSharp.Molecules**: A .NET library to open and process molecular files (like `.cif`), providing a foundational data model.
    *   **ChemAxon's JChem .NET API**: A commercial, professional-grade library for integrating chemical structure handling, including GUI support with their MarvinSketch editor.
    *   **EPAM's Indigo**: A universal cheminformatics toolkit that boasts .NET bindings for tasks like molecular fingerprinting and substructure search.

### ⚡ Performance Considerations

You're right to be mindful of performance when mixing managed and unmanaged code. P/Invoke calls have a non-zero cost, but it's generally minimal unless you're making millions of them every frame. The real performance heavy-lifting happens inside the native library itself.

To keep your simulations fast, follow these best practices:

*   **Minimize Crossings**: Design your code to make fewer, chunky calls to the native library that process large chunks of data, rather than many fine-grained calls.
*   **Use Appropriate Types**: Match your C# data types precisely to the native C types to avoid expensive automatic conversions (e.g., `int` for `int`, `float` for `float`).
*   **Organize Declarations**: Wrap your `[DllImport]` declarations in a class that mirrors the native library's name. This helps with maintainability and leverages C# language features for safety.

### 📝 Summary & Your Path Forward

Integrating C++ libraries into your C# simulation environment is a well-trodden path. It's not magic, but the tools and practices are mature. You have a spectrum of options, from using high-level wrappers like `BulletSharpPInvoke` to using code generators like `CppSharp`. Your plan is solid, and the open-source and commercial ecosystems provide the building blocks you need.

If you'd like to explore a specific approach in more detail—maybe a deeper look at setting up `BulletSharpPInvoke` or a quick test of calling a simple C function from C#—just let me know.

---

# Kimi 2.6

  
   Great questions — let me break this down clearly.

---

## 1. C# ↔ C++ Interop: How Easy Is It?

**Short answer: Very easy for C libraries. Moderate for C++ classes.** The key issue is **name mangling** and **ABI compatibility**.

### The Core Problem

C++ compilers mangle function names (encode type info into the symbol). C# P/Invoke expects **C-style unmangled symbols**. So you cannot directly call C++ class methods from C# .

### Two Solutions

| Approach | How It Works | Best For |
|----------|-------------|----------|
| **C Wrapper (P/Invoke)** | Write a thin C API around your C++ library, compile to `.so`/`.dll` | Production, cross-platform |
| **C++/CLI** | Write a managed C++ wrapper layer | Windows-only, tight integration |

### Example: Wrapping a C++ Library for C#

**C++ side (`mylib.cpp`) — compile with `g++ -shared -fPIC -o libmylib.so mylib.cpp`:**
```cpp
#include <cmath>

// C++ class we want to use
class PhysicsEngine {
public:
    void step(float dt) { /* ... */ }
    float getEnergy() { return 42.0f; }
};

// === C wrapper ===
extern "C" {  // CRITICAL: prevents name mangling
    typedef void* PhysicsHandle;
    
    PhysicsHandle physics_create() {
        return new PhysicsEngine();
    }
    
    void physics_step(PhysicsHandle h, float dt) {
        static_cast<PhysicsEngine*>(h)->step(dt);
    }
    
    float physics_get_energy(PhysicsHandle h) {
        return static_cast<PhysicsEngine*>(h)->getEnergy();
    }
    
    void physics_destroy(PhysicsHandle h) {
        delete static_cast<PhysicsEngine*>(h);
    }
}
```

**C# side:**
```csharp
using System.Runtime.InteropServices;

public class PhysicsWrapper : IDisposable
{
    // Modern .NET 7+ way: source-generated, faster than DllImport
    [LibraryImport("mylib", EntryPoint = "physics_create")]
    private static partial nint PhysicsCreate();
    
    [LibraryImport("mylib", EntryPoint = "physics_step")]
    private static partial void PhysicsStep(nint handle, float dt);
    
    [LibraryImport("mylib", EntryPoint = "physics_get_energy")]
    private static partial float PhysicsGetEnergy(nint handle);
    
    [LibraryImport("mylib", EntryPoint = "physics_destroy")]
    private static partial void PhysicsDestroy(nint handle);
    
    private nint _handle;
    
    public PhysicsWrapper() => _handle = PhysicsCreate();
    public void Step(float dt) => PhysicsStep(_handle, dt);
    public float Energy => PhysicsGetEnergy(_handle);
    
    public void Dispose()
    {
        if (_handle != 0) { PhysicsDestroy(_handle); _handle = 0; }
    }
}
```

**Key rules :**
- Use `[LibraryImport]` (not `[DllImport]`) on .NET 7+ — it's source-generated and faster
- Mark project `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`
- Use `extern "C"` on the C++ side
- For structs, use `[StructLayout(LayoutKind.Sequential)]` to match C++ memory layout

---

## 2. How PicoGK Does It (OpenVDB Integration)

PicoGK uses a **C++ runtime module** as the execution layer with **C# as the high-level API** . They distribute:

- A **native runtime** (closed-source `.dll`/`.so`) containing OpenVDB + their C++ kernel
- A **C# NuGet package** that P/Invokes into the runtime
- The C# layer handles: voxel fields, mesh operations, lattice generation, viewer

This is the **standard pattern** for heavy C++ libraries in .NET:
1. C++ core does the heavy lifting (OpenVDB's sparse voxel grids)
2. Thin C API exports the functions
3. C# wrapper provides idiomatic .NET API

For OpenVDB specifically, you'd follow the same pattern — wrap `openvdb::Grid`, `openvdb::tools::meshToVolume`, etc. in C functions, then call them from C#.

---

## 3. Bullet Physics in C#

**BulletSharp** is the go-to wrapper. There are two versions :

| Version | Technology | Cross-Platform? | Status |
|---------|-----------|-----------------|--------|
| **BulletSharp (C++/CLI)** | C++/CLI wrapper | Windows only | Mature, but Windows-only |
| **BulletSharpPInvoke** | P/Invoke into `libbulletc.so` | **Yes** (Linux/Windows/macOS) | Recommended |

**Usage:**
```bash
dotnet add package BulletSharp
```

```csharp
using BulletSharp;

// Create physics world
var broadphase = new DbvtBroadphase();
var collisionConfig = new DefaultCollisionConfiguration();
var dispatcher = new CollisionDispatcher(collisionConfig);
var solver = new SequentialImpulseConstraintSolver();
var world = new DiscreteDynamicsWorld(dispatcher, broadphase, solver, collisionConfig);
world.Gravity = new Vector3(0, -9.81f, 0);

// Create rigid body
var shape = new SphereShape(1.0f);
var motionState = new DefaultMotionState(Matrix4x4.Identity);
var rbInfo = new RigidBodyConstructionInfo(1.0f, motionState, shape);
var body = new RigidBody(rbInfo);
world.AddRigidBody(body);

// Step simulation
world.StepSimulation(1.0f / 60.0f);
```

---

## 4. Molecular Editors in C#

**Short answer: Not really.** The major molecular editors (Avogadro, Jmol, PyMOL, ChimeraX) are C++/Python. There are **no mature C# molecular editors** equivalent to Avogadro.

However, you can build one with the stack we've discussed:

| Component | C# Option |
|-----------|-----------|
| **3D rendering** | Silk.NET.OpenGL or Veldrid |
| **Molecule parsing** | ChemSharp (reads PDB, XYZ, CIF, SDF) |
| **Ball-and-stick rendering** | Custom GL shaders (not hard) |
| **Volumetric data** | PicoGK (OpenVDB-based) |
| **UI** | ImGui.NET (dense tool panels) |

**Building a minimal molecule viewer:**
```csharp
// Parse PDB file
var molecule = ChemSharp.Molecules.MoleculeReader.Read("protein.pdb");

// Extract atoms
foreach (var atom in molecule.Atoms)
{
    // atom.Element, atom.Position (x,y,z)
    // Render as sphere in OpenGL
    RenderSphere(atom.Position, radius: GetVdwRadius(atom.Element), color: GetElementColor(atom.Element));
}

// Extract bonds
foreach (var bond in molecule.Bonds)
{
    RenderCylinder(bond.Atom1.Position, bond.Atom2.Position, radius: 0.15f);
}
```

---

## 5. DFT / Quantum Chemistry from C#

For DFT codes (like Quantum ESPRESSO, VASP, GPAW), you have two paths:

| Approach | How | Effort |
|----------|-----|--------|
| **File-based** | Run DFT externally, parse output (XML, JSON, HDF5) | Low — just I/O |
| **Library binding** | Wrap libxc, FFTW, or similar in C# | High — but doable |

**Practical recommendation:** Use **file-based interoperability**. Most DFT codes output:
- Charge densities (`.cube`, `.xsf`)
- Band structures (JSON/XML)
- Trajectories (`.xyz`, `.pdb`)

Parse these in C# and visualize with your OpenGL/ScottPlot stack.

For **on-the-fly DFT** (tight-binding, small systems), consider wrapping:
- **libint** (integrals) — C API available
- **FFTW** (FFT) — already has C API, easy to P/Invoke
- **BLAS/LAPACK** — use Math.NET or Intel MKL

---

## 6. Summary: Your Complete .NET Simulation Stack

```
┌──────────────────────────────────────────────────────────────┐
│  GUI: ImGui.NET (dense) or Avalonia (standard desktop)       │
├──────────────────────────────────────────────────────────────┤
│  Visualization:                                              │
│  ├─ Silk.NET.OpenGL  → 3D molecules, fields, particles       │
│  ├─ ScottPlot        → 2D spectra, band structures           │
│  └─ PicoGK           → Voxel fields, lattices, implicit surf │
├──────────────────────────────────────────────────────────────┤
│  Physics / Simulation:                                       │
│  ├─ BulletSharpPInvoke → Rigid body dynamics                 │
│  ├─ BepuPhysics2       → Pure C# physics (alternative)       │
│  ├─ Custom OpenCL      → N-body, MD, PDEs                    │
│  └─ C++ wrappers       → OpenVDB, DFT libs, custom codes     │
├──────────────────────────────────────────────────────────────┤
│  Chemistry I/O:                                              │
│  ├─ ChemSharp          → PDB, XYZ, CIF, SDF                  │
│  ├─ Custom parsers     → Cube, XSF, CHGCAR                   │
│  └─ MessagePack        → Fast binary state serialization     │
├──────────────────────────────────────────────────────────────┤
│  Math:                                                       │
│  ├─ Math.NET Numerics → LA, FFT, integration                │
│  ├─ OpenTK.Mathematics → Vectors, matrices, quaternions      │
│  └─ MKL/BLAS via P/Invoke → Heavy linear algebra             │
├──────────────────────────────────────────────────────────────┤
│  Profiling:                                                  │
│  ├─ BenchmarkDotNet  → Algorithm benchmarks                  │
│  ├─ dotnet-counters  → Production monitoring                 │
│  └─ dotTrace/dotMemory → Deep profiling (Rider)              │
└──────────────────────────────────────────────────────────────┘
```

**For C++ integration:** The pattern is always the same — write a **C wrapper**, compile to `.so`, P/Invoke from C#. It's mechanical work, not hard. The PicoGK model is exactly what you should copy.