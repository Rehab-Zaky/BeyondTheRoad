using System;
using OpenTK.Mathematics;

namespace BeyondTheRoad.Graphics
{
    /// <summary>
    /// The five 2D geometric transformations of the course, written out
    /// explicitly as 4x4 homogeneous matrices (z is unused in 2D).
    ///
    /// CONVENTION (same as OpenTK / LearnOpenTK): ROW vectors.
    ///     p' = p * M          (the shader computes  vec4(p,0,1) * uModel)
    /// so a chain "first A, then B, then C" is written   A * B * C.
    ///
    /// Where each one is used (see docs/COMPLIANCE.md for the full list):
    ///   Translation : every moving object (clouds, trees, car, pedestrians...)
    ///   Rotation    : car wheels about their hubs, sun rays, speedometer needle
    ///   Scaling     : pulsing sun, growing dust particles, depth-scaled objects
    ///   Reflection  : pedestrians/oncoming vehicles facing the other way
    ///   Shearing    : grass, palm trees and flags swaying in the wind
    /// </summary>
    public static class Transformations
    {
        /// <summary>T(tx,ty): moves every point by (tx,ty). Lives in the 4th row.</summary>
        public static Matrix4 Translate(float tx, float ty)
        {
            Matrix4 m = Matrix4.Identity;
            m.M41 = tx;
            m.M42 = ty;
            return m;
        }

        /// <summary>
        /// R(θ): counter-clockwise rotation about the origin.
        ///   x' = x·cosθ − y·sinθ
        ///   y' = x·sinθ + y·cosθ
        /// With row vectors this gives  | cos  sin |
        ///                              |-sin  cos |
        /// </summary>
        public static Matrix4 Rotate(float radians)
        {
            float c = MathF.Cos(radians), s = MathF.Sin(radians);
            Matrix4 m = Matrix4.Identity;
            m.M11 = c;  m.M12 = s;
            m.M21 = -s; m.M22 = c;
            return m;
        }

        /// <summary>S(sx,sy): scales about the origin.</summary>
        public static Matrix4 Scale(float sx, float sy)
        {
            Matrix4 m = Matrix4.Identity;
            m.M11 = sx;
            m.M22 = sy;
            return m;
        }

        public static Matrix4 Scale(float s) => Scale(s, s);

        /// <summary>Reflection across the Y axis (mirror left/right): x' = −x.</summary>
        public static Matrix4 ReflectX()
        {
            Matrix4 m = Matrix4.Identity;
            m.M11 = -1f;
            return m;
        }

        /// <summary>Reflection across the X axis (mirror up/down): y' = −y.</summary>
        public static Matrix4 ReflectY()
        {
            Matrix4 m = Matrix4.Identity;
            m.M22 = -1f;
            return m;
        }

        /// <summary>
        /// Shear along X proportional to Y:  x' = x + k·y ,  y' = y.
        /// The bottom of an object (y = 0) stays fixed while its top slides
        /// sideways, which is exactly how grass, palms and flags sway.
        /// </summary>
        public static Matrix4 ShearX(float k)
        {
            Matrix4 m = Matrix4.Identity;
            m.M21 = k;
            return m;
        }

        /// <summary>Shear along Y proportional to X:  y' = y + k·x.</summary>
        public static Matrix4 ShearY(float k)
        {
            Matrix4 m = Matrix4.Identity;
            m.M12 = k;
            return m;
        }

        /// <summary>
        /// Applies M about a pivot instead of the origin:
        ///   T(−pivot) · M · T(pivot)
        /// (used e.g. to spin a wheel around its own hub).
        /// </summary>
        public static Matrix4 About(float px, float py, Matrix4 m)
            => Translate(-px, -py) * m * Translate(px, py);

        /// <summary>
        /// Orthographic projection mapping the virtual world rectangle
        /// [0,width] x [0,height] onto clip space [−1,1]².
        /// </summary>
        public static Matrix4 Ortho(float width, float height)
        {
            Matrix4 m = Matrix4.Identity;
            m.M11 = 2f / width;
            m.M22 = 2f / height;
            m.M33 = -1f;
            m.M41 = -1f;
            m.M42 = -1f;
            return m;
        }
    }
}
