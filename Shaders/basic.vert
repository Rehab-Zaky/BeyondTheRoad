#version 330 core
// ---------------------------------------------------------------------------
// BEYOND THE ROAD - vertex shader
// Every vertex carries its own position (location 0) AND its own colour
// (location 1). The colour is forwarded unchanged to the fragment shader,
// where the rasterizer has interpolated it across the primitive.
//
// Transformations are applied HERE, on the GPU, by multiplying the vertex by
//   uModel      : the object's transformation (translate / rotate / scale /
//                 reflect / shear, built in Graphics/Transformations.cs)
//   uProjection : orthographic projection of the 1600 x 900 virtual world.
// OpenTK's Matrix4 uses the row-vector convention, so the vector is on the left.
// ---------------------------------------------------------------------------
layout (location = 0) in vec2 aPosition;
layout (location = 1) in vec4 aColor;

uniform mat4 uModel;
uniform mat4 uProjection;

out vec4 vColor;

void main()
{
    gl_Position = vec4(aPosition, 0.0, 1.0) * uModel * uProjection;
    vColor = aColor;
    gl_PointSize = 3.0; // size of GL_POINTS (stars, dust, road grit)
}
