using System;
using BeyondTheRoad.Graphics;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace BeyondTheRoad.UI
{
    /// <summary>
    /// Text through pure OpenGL geometry: each glyph is a list of pixel runs (FontData, generated from
    /// DejaVu Sans Bold) emitted as triangles, so no texture / external library is needed.
    /// </summary>
    public sealed class TextRenderer
    {
        private readonly Renderer2D _r;
        public TextRenderer(Renderer2D r) { _r = r; }

        public float Measure(string s, float scale)
        {
            float w = 0;
            foreach (char ch in s) { int i = ch - 32; if (i >= 0 && i < FontData.Advance.Length) w += FontData.Advance[i]; }
            return w * scale;
        }

        /// <summary>Draws text with its baseline-top-left at (x,y_top). y is the TOP of the text in world coordinates (y up).</summary>
        public void Draw(string s, float x, float yTop, float scale, Color4 c, bool centered = false)
        {
            if (centered) x -= Measure(s, scale) * 0.5f;
            var v = _r.Scratch; int k = 0; float pen = x;
            foreach (char ch in s)
            {
                int gi = ch - 32; if (gi < 0 || gi >= FontData.Advance.Length) continue;
                var runs = FontData.Runs[gi];
                for (int i = 0; i < runs.Length; i += 3)
                {
                    float y0 = yTop - runs[i] * scale, y1 = y0 - scale;
                    float x0 = pen + runs[i + 1] * scale, x1 = pen + runs[i + 2] * scale;
                    if (k + 6 > v.Length) { _r.Draw(PrimitiveType.Triangles, k); k = 0; }
                    v[k++] = new Vertex(x0, y0, c); v[k++] = new Vertex(x1, y0, c); v[k++] = new Vertex(x1, y1, c);
                    v[k++] = new Vertex(x0, y0, c); v[k++] = new Vertex(x1, y1, c); v[k++] = new Vertex(x0, y1, c);
                }
                pen += FontData.Advance[gi] * scale;
                if (k > 60000) { _r.Draw(PrimitiveType.Triangles, k); k = 0; }
            }
            _r.Draw(PrimitiveType.Triangles, k);
        }

        /// <summary>Pre-shaped Arabic faculty name (for the building sign), drawn from (x,yTop).</summary>
        public void DrawArabicFaculty(float x, float yTop, float scale, Color4 c)
        {
            var runs = FontData.ArabicFacultyRuns; var v = _r.Scratch; int k = 0;
            for (int i = 0; i < runs.Length; i += 3)
            {
                float y0 = yTop - runs[i] * scale, y1 = y0 - scale;
                float x0 = x + runs[i + 1] * scale, x1 = x + runs[i + 2] * scale;
                v[k++] = new Vertex(x0, y0, c); v[k++] = new Vertex(x1, y0, c); v[k++] = new Vertex(x1, y1, c);
                v[k++] = new Vertex(x0, y0, c); v[k++] = new Vertex(x1, y1, c); v[k++] = new Vertex(x0, y1, c);
            }
            _r.Draw(PrimitiveType.Triangles, k);
        }
    }
}
