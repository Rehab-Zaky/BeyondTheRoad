using System;
using System.Collections.Generic;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Graphics
{
    /// <summary>One vertex = position (location 0) + colour (location 1). 6 floats.</summary>
    public struct Vertex
    {
        public float X, Y, R, G, B, A;
        public Vertex(float x, float y, Color4 c) { X = x; Y = y; R = c.R; G = c.G; B = c.B; A = c.A; }
    }

    /// <summary>
    /// Owns the VAO/VBO and the shader. All drawing goes through Draw():
    /// vertices are streamed into one dynamic VBO, and the CURRENT MODEL MATRIX
    /// (top of a matrix stack) is sent as a uniform, so transformations run in the vertex shader.
    /// Matrix stack: Push(m) makes m apply FIRST (local), then the parent chain
    /// (row-vector convention: child * parent) => hierarchical transforms.
    /// </summary>
    public sealed class Renderer2D : IDisposable
    {
        public const float WorldW = 1600f, WorldH = 900f;
        private const int MaxVerts = 1 << 16;

        private readonly Shader _shader;
        private readonly int _vao, _vbo;
        private readonly Vertex[] _scratch = new Vertex[MaxVerts];
        private readonly Stack<Matrix4> _stack = new Stack<Matrix4>();
        private Matrix4 _model = Matrix4.Identity;
        public float Fade; // 0..1 darkening used by scene transitions

        public Renderer2D()
        {
            _shader = new Shader("Shaders/basic.vert", "Shaders/basic.frag");
            _vao = GL.GenVertexArray();
            _vbo = GL.GenBuffer();
            GL.BindVertexArray(_vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, MaxVerts * 6 * sizeof(float), IntPtr.Zero, BufferUsageHint.StreamDraw);
            GL.EnableVertexAttribArray(0);
            GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 6 * sizeof(float), 0);
            GL.EnableVertexAttribArray(1);
            GL.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, 6 * sizeof(float), 2 * sizeof(float));
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
        }

        public void Begin()
        {
            _shader.Use();
            _shader.SetMatrix4("uProjection", Transformations.Ortho(WorldW, WorldH));
            _shader.SetFloat("uFade", Fade);
            _stack.Clear();
            _model = Matrix4.Identity;
        }

        public void Push(Matrix4 local) { _stack.Push(_model); _model = local * _model; }
        public void Pop() { _model = _stack.Pop(); }

        /// <summary>Scratch buffer shared by Shapes to avoid per-frame allocations.</summary>
        public Vertex[] Scratch => _scratch;

        public void Draw(PrimitiveType type, int count)
        {
            if (count <= 0) return;
            _shader.SetMatrix4("uModel", _model);
            GL.BindVertexArray(_vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
            GL.BufferSubData(BufferTarget.ArrayBuffer, IntPtr.Zero, count * 6 * sizeof(float), _scratch);
            GL.DrawArrays(type, 0, count);
        }

        public void Dispose()
        {
            GL.DeleteBuffer(_vbo);
            GL.DeleteVertexArray(_vao);
            _shader.Dispose();
        }
    }
}
