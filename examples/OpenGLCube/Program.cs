using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

var options = WindowOptions.Default;
options.Size = new Vector2D<int>(800, 600);
options.Title = "Silk.NET OpenGL Cube";
var window = Window.Create(options);

GL? gl = null;
uint vao = 0, vbo = 0, ebo = 0, shaderProgram = 0;
int modelLoc = 0, viewLoc = 0, projLoc = 0;
float[] viewMatrixData = new float[16];
float[] projMatrixData = new float[16];
float[] modelMatrixData = new float[16];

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

unsafe void SetUniformMatrix4(GL gl, int location, float[] data) {
    fixed (float* ptr = data) {
        gl.UniformMatrix4(location, 1, false, ptr);
    }
}

void MatrixToArray(Matrix4X4<float> matrix, float[] array) {
    array[0] = matrix.M11; array[1] = matrix.M12; array[2] = matrix.M13; array[3] = matrix.M14;
    array[4] = matrix.M21; array[5] = matrix.M22; array[6] = matrix.M23; array[7] = matrix.M24;
    array[8] = matrix.M31; array[9] = matrix.M32; array[10] = matrix.M33; array[11] = matrix.M34;
    array[12] = matrix.M41; array[13] = matrix.M42; array[14] = matrix.M43; array[15] = matrix.M44;
}

unsafe void SetupVertexAttribPointer(GL gl, uint index, int size, VertexAttribPointerType type, bool normalized, uint stride, nint offset) {
    gl.VertexAttribPointer(index, size, (GLEnum)type, normalized, stride, (void*)offset);
}

unsafe void DrawElements(GL gl, PrimitiveType mode, uint count, DrawElementsType type) {
    gl.DrawElements(mode, count, type, (void*)0);
}

window.Load += () => {
    gl = window.CreateOpenGL();
    gl.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
    gl.Enable(EnableCap.DepthTest);
    vao = gl.GenVertexArray();
    gl.BindVertexArray(vao);
    vbo = gl.GenBuffer();
    gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
    gl.BufferData<float>(BufferTargetARB.ArrayBuffer, vertices, BufferUsageARB.StaticDraw);
    ebo = gl.GenBuffer();
    gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);
    gl.BufferData<uint>(BufferTargetARB.ElementArrayBuffer, indices, BufferUsageARB.StaticDraw);
    SetupVertexAttribPointer(gl, 0, 3, VertexAttribPointerType.Float, false, (uint)(6 * sizeof(float)), 0);
    gl.EnableVertexAttribArray(0);
    SetupVertexAttribPointer(gl, 1, 3, VertexAttribPointerType.Float, false, (uint)(6 * sizeof(float)), 3 * sizeof(float));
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
    
    var view = Matrix4X4.CreateTranslation(new Vector3D<float>(0, 0, -3));
    var projection = Matrix4X4.CreatePerspectiveFieldOfView((float)(Math.PI / 4.0), 800f/600f, 0.1f, 100f);
    
    MatrixToArray(view, viewMatrixData);
    MatrixToArray(projection, projMatrixData);
    
    SetUniformMatrix4(gl, viewLoc, viewMatrixData);
    SetUniformMatrix4(gl, projLoc, projMatrixData);
};

float angle = 0;
window.Render += delta => {
    gl!.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
    gl.UseProgram(shaderProgram);
    angle += 90 * (float)delta;
    var model = Matrix4X4.CreateRotationY((float)(angle * Math.PI / 180.0));
    
    MatrixToArray(model, modelMatrixData);
    SetUniformMatrix4(gl, modelLoc, modelMatrixData);
    
    gl.BindVertexArray(vao);
    DrawElements(gl, PrimitiveType.Triangles, (uint)indices.Length, DrawElementsType.UnsignedInt);
};

window.Run();
