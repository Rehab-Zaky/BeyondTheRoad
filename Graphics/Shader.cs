using System;
using System.Collections.Generic;
using System.IO;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Graphics
{
    /// <summary>
    /// Compiles and links a GLSL vertex + fragment shader pair and offers
    /// typed helpers to set uniforms. Uniform locations are cached so the
    /// render loop never calls glGetUniformLocation more than once per name.
    /// </summary>
    public sealed class Shader : IDisposable
    {
        public int Handle { get; }
        private readonly Dictionary<string, int> _uniforms = new Dictionary<string, int>();
        private bool _disposed;

        public Shader(string vertexPath, string fragmentPath)
        {
            // Relative paths: shaders are copied next to the executable (see .csproj).
            string baseDir = AppContext.BaseDirectory;
            string vSrc = File.ReadAllText(Path.Combine(baseDir, vertexPath));
            string fSrc = File.ReadAllText(Path.Combine(baseDir, fragmentPath));

            int vs = Compile(ShaderType.VertexShader, vSrc);
            int fs = Compile(ShaderType.FragmentShader, fSrc);

            Handle = GL.CreateProgram();
            GL.AttachShader(Handle, vs);
            GL.AttachShader(Handle, fs);
            GL.LinkProgram(Handle);
            GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int ok);
            if (ok == 0)
                throw new Exception("Shader link error: " + GL.GetProgramInfoLog(Handle));

            // The individual shader objects are no longer needed once linked.
            GL.DetachShader(Handle, vs);
            GL.DetachShader(Handle, fs);
            GL.DeleteShader(vs);
            GL.DeleteShader(fs);

            GL.GetProgram(Handle, GetProgramParameterName.ActiveUniforms, out int count);
            for (int i = 0; i < count; i++)
            {
                string name = GL.GetActiveUniform(Handle, i, out _, out _);
                _uniforms[name] = GL.GetUniformLocation(Handle, name);
            }
        }

        private static int Compile(ShaderType type, string source)
        {
            int id = GL.CreateShader(type);
            GL.ShaderSource(id, source);
            GL.CompileShader(id);
            GL.GetShader(id, ShaderParameter.CompileStatus, out int ok);
            if (ok == 0)
                throw new Exception($"{type} compile error: {GL.GetShaderInfoLog(id)}");
            return id;
        }

        public void Use() => GL.UseProgram(Handle);

        private int Loc(string name) => _uniforms.TryGetValue(name, out int l) ? l : -1;

        public void SetMatrix4(string name, Matrix4 m)
        {
            // transpose = true: OpenTK matrices are row-major, GLSL is column-major. Transposing on upload lets the shader
            // use the same row-vector convention as C#:  vec4(p,0,1) * uModel * uProjection  (as in LearnOpenTK).
            GL.UniformMatrix4(Loc(name), true, ref m);
        }

        public void SetFloat(string name, float v) => GL.Uniform1(Loc(name), v);

        public void Dispose()
        {
            if (_disposed) return;
            GL.DeleteProgram(Handle);
            _disposed = true;
        }
    }
}
