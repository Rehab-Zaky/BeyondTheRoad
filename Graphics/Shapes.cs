using System;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Graphics
{
    /// <summary>
    /// Reusable shape functions (course requirement #2: Line, Circle, Ellipse)
    /// plus the other primitive builders. Each function fills the renderer's scratch
    /// buffer and issues ONE draw call with the stated OpenGL primitive type:
    ///   Line/Lines          -> GL_LINES
    ///   LineStrip           -> GL_LINE_STRIP
    ///   Ring/EllipseOutline -> GL_LINE_LOOP
    ///   Rect/Quad/Triangle  -> GL_TRIANGLES
    ///   Strip               -> GL_TRIANGLE_STRIP
    ///   Circle/Ellipse/Fan  -> GL_TRIANGLE_FAN
    ///   Points              -> GL_POINTS
    /// </summary>
    public static class Shapes
    {
        // ---- the three "lab" functions -------------------------------------------------
        /// <summary>DrawLine: endpoints + colour (GL_LINES, 1px) or thick (quad of two triangles).</summary>
        public static void DrawLine(Renderer2D r, float x1, float y1, float x2, float y2, Color4 c, float width = 1f)
        {
            if (width <= 1.5f)
            {
                var v = r.Scratch;
                v[0] = new Vertex(x1, y1, c); v[1] = new Vertex(x2, y2, c);
                r.Draw(PrimitiveType.Lines, 2);
                return;
            }
            float dx = x2 - x1, dy = y2 - y1, len = MathF.Sqrt(dx * dx + dy * dy);
            if (len < 1e-4f) return;
            float nx = -dy / len * width * 0.5f, ny = dx / len * width * 0.5f;
            Quad(r, x1 + nx, y1 + ny, x2 + nx, y2 + ny, x2 - nx, y2 - ny, x1 - nx, y1 - ny, c);
        }

        /// <summary>DrawCircle: centre + radius + colour (GL_TRIANGLE_FAN). Centre/edge colours allow radial gradients.</summary>
        public static void DrawCircle(Renderer2D r, float cx, float cy, float rad, Color4 c, int seg = 40)
            => DrawCircle(r, cx, cy, rad, c, c, seg);

        public static void DrawCircle(Renderer2D r, float cx, float cy, float rad, Color4 centre, Color4 edge, int seg = 40)
            => DrawEllipse(r, cx, cy, rad, rad, centre, edge, seg);

        /// <summary>DrawEllipse: centre + radii (rx, ry) + colour (GL_TRIANGLE_FAN).</summary>
        public static void DrawEllipse(Renderer2D r, float cx, float cy, float rx, float ry, Color4 c, int seg = 40)
            => DrawEllipse(r, cx, cy, rx, ry, c, c, seg);

        public static void DrawEllipse(Renderer2D r, float cx, float cy, float rx, float ry, Color4 centre, Color4 edge, int seg = 40)
        {
            seg = Math.Min(seg, 400);
            var v = r.Scratch;
            v[0] = new Vertex(cx, cy, centre);
            for (int i = 0; i <= seg; i++)
            {
                float a = MathHelper.TwoPi * i / seg;
                v[i + 1] = new Vertex(cx + MathF.Cos(a) * rx, cy + MathF.Sin(a) * ry, edge);
            }
            r.Draw(PrimitiveType.TriangleFan, seg + 2);
        }

        // ---- outlines (Line Loop) ------------------------------------------------------
        public static void EllipseOutline(Renderer2D r, float cx, float cy, float rx, float ry, Color4 c, int seg = 40)
        {
            var v = r.Scratch;
            for (int i = 0; i < seg; i++)
            {
                float a = MathHelper.TwoPi * i / seg;
                v[i] = new Vertex(cx + MathF.Cos(a) * rx, cy + MathF.Sin(a) * ry, c);
            }
            r.Draw(PrimitiveType.LineLoop, seg);
        }
        public static void Ring(Renderer2D r, float cx, float cy, float rad, Color4 c, int seg = 40) => EllipseOutline(r, cx, cy, rad, rad, c, seg);

        /// <summary>Thick ring as a triangle strip between two radii.</summary>
        public static void Annulus(Renderer2D r, float cx, float cy, float r0, float r1, Color4 c, int seg = 40)
        {
            var v = r.Scratch;
            for (int i = 0; i <= seg; i++)
            {
                float a = MathHelper.TwoPi * i / seg, co = MathF.Cos(a), si = MathF.Sin(a);
                v[2 * i] = new Vertex(cx + co * r0, cy + si * r0, c);
                v[2 * i + 1] = new Vertex(cx + co * r1, cy + si * r1, c);
            }
            r.Draw(PrimitiveType.TriangleStrip, 2 * (seg + 1));
        }

        public static void LineStrip(Renderer2D r, float[] xy, int n, Color4 c)
        {
            var v = r.Scratch;
            for (int i = 0; i < n; i++) v[i] = new Vertex(xy[2 * i], xy[2 * i + 1], c);
            r.Draw(PrimitiveType.LineStrip, n);
        }

        public static void Point(Renderer2D r, float x, float y, Color4 c)
        {
            r.Scratch[0] = new Vertex(x, y, c);
            r.Draw(PrimitiveType.Points, 1);
        }

        // ---- filled primitives (Triangles) ---------------------------------------------
        public static void Triangle(Renderer2D r, float x1, float y1, float x2, float y2, float x3, float y3, Color4 c)
            => Triangle(r, x1, y1, c, x2, y2, c, x3, y3, c);

        /// <summary>Per-vertex colours: the rasterizer interpolates them (course req. #3).</summary>
        public static void Triangle(Renderer2D r, float x1, float y1, Color4 c1, float x2, float y2, Color4 c2, float x3, float y3, Color4 c3)
        {
            var v = r.Scratch;
            v[0] = new Vertex(x1, y1, c1); v[1] = new Vertex(x2, y2, c2); v[2] = new Vertex(x3, y3, c3);
            r.Draw(PrimitiveType.Triangles, 3);
        }

        public static void Quad(Renderer2D r, float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, Color4 c)
            => Quad(r, x1, y1, c, x2, y2, c, x3, y3, c, x4, y4, c);

        public static void Quad(Renderer2D r, float x1, float y1, Color4 c1, float x2, float y2, Color4 c2,
                                float x3, float y3, Color4 c3, float x4, float y4, Color4 c4)
        {
            var v = r.Scratch;
            v[0] = new Vertex(x1, y1, c1); v[1] = new Vertex(x2, y2, c2); v[2] = new Vertex(x3, y3, c3);
            v[3] = new Vertex(x1, y1, c1); v[4] = new Vertex(x3, y3, c3); v[5] = new Vertex(x4, y4, c4);
            r.Draw(PrimitiveType.Triangles, 6);
        }

        public static void Rect(Renderer2D r, float x, float y, float w, float h, Color4 c)
            => Quad(r, x, y, x + w, y, x + w, y + h, x, y + h, c);

        /// <summary>Vertical gradient rectangle (top colour -> bottom colour).</summary>
        public static void RectV(Renderer2D r, float x, float y, float w, float h, Color4 top, Color4 bottom)
            => Quad(r, x, y, bottom, x + w, y, bottom, x + w, y + h, top, x, y + h, top);

        public static void RectH(Renderer2D r, float x, float y, float w, float h, Color4 left, Color4 right)
            => Quad(r, x, y, left, x + w, y, right, x + w, y + h, right, x, y + h, left);

        /// <summary>Convex polygon as a triangle fan. pts = x,y pairs.</summary>
        public static void Fan(Renderer2D r, float[] pts, int n, Color4 c)
        {
            var v = r.Scratch;
            float cx = 0, cy = 0;
            for (int i = 0; i < n; i++) { cx += pts[2 * i]; cy += pts[2 * i + 1]; }
            cx /= n; cy /= n;
            v[0] = new Vertex(cx, cy, c);
            for (int i = 0; i <= n; i++) v[i + 1] = new Vertex(pts[2 * (i % n)], pts[2 * (i % n) + 1], c);
            r.Draw(PrimitiveType.TriangleFan, n + 2);
        }

        /// <summary>Rounded rectangle (fan around the centre).</summary>
        public static void RoundRect(Renderer2D r, float x, float y, float w, float h, float rad, Color4 c)
        {
            rad = Math.Min(rad, Math.Min(w, h) * 0.5f);
            var v = r.Scratch; int k = 0, seg = 8;
            v[k++] = new Vertex(x + w * 0.5f, y + h * 0.5f, c);
            float[] cx = { x + w - rad, x + rad, x + rad, x + w - rad };
            float[] cy = { y + h - rad, y + h - rad, y + rad, y + rad };
            for (int q = 0; q < 4; q++)
                for (int i = 0; i <= seg; i++)
                {
                    float a = MathHelper.PiOver2 * (q + (float)i / seg);
                    v[k++] = new Vertex(cx[q] + MathF.Cos(a) * rad, cy[q] + MathF.Sin(a) * rad, c);
                }
            v[k++] = v[1];
            r.Draw(PrimitiveType.TriangleFan, k);
        }

        public static void RectOutline(Renderer2D r, float x, float y, float w, float h, Color4 c)
        {
            var v = r.Scratch;
            v[0] = new Vertex(x, y, c); v[1] = new Vertex(x + w, y, c); v[2] = new Vertex(x + w, y + h, c); v[3] = new Vertex(x, y + h, c);
            r.Draw(PrimitiveType.LineLoop, 4);
        }

        /// <summary>
        /// Batched grid of rectangles (windows, tiles, bricks) in ONE draw call (GL_TRIANGLES).
        /// A cell is "lit" when a hash of (seed,col,row) falls under litProb.
        /// </summary>
        public static void GridRects(Renderer2D r, float x, float y, int cols, int rows, float w, float h,
                                     float gx, float gy, Color4 off, Color4 lit, float litProb, int seed)
        {
            var v = r.Scratch; int k = 0;
            for (int j = 0; j < rows; j++)
                for (int i = 0; i < cols; i++)
                {
                    if (k + 6 > v.Length) { r.Draw(PrimitiveType.Triangles, k); k = 0; }
                    uint hsh = (uint)(seed * 73856093) ^ (uint)(i * 19349663) ^ (uint)(j * 83492791);
                    hsh ^= hsh >> 13; hsh *= 0x5bd1e995; hsh ^= hsh >> 15;
                    Color4 c = (hsh % 1000) / 1000f < litProb ? lit : off;
                    float x0 = x + i * (w + gx), y0 = y + j * (h + gy);
                    v[k++] = new Vertex(x0, y0, c); v[k++] = new Vertex(x0 + w, y0, c); v[k++] = new Vertex(x0 + w, y0 + h, c);
                    v[k++] = new Vertex(x0, y0, c); v[k++] = new Vertex(x0 + w, y0 + h, c); v[k++] = new Vertex(x0, y0 + h, c);
                }
            r.Draw(PrimitiveType.Triangles, k);
        }
    }
}
