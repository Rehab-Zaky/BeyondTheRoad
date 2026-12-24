#version 330 core
// ---------------------------------------------------------------------------
// BEYOND THE ROAD - fragment shader
// vColor is the per-vertex colour interpolated by the rasterizer
// (e.g. sky gradients, headlight beams fading to transparent).
// uFade darkens the whole frame during a scene transition (0 = none, 1 = black).
// ---------------------------------------------------------------------------
in vec4 vColor;

uniform float uFade;

out vec4 FragColor;

void main()
{
    FragColor = vec4(vColor.rgb * (1.0 - uFade), vColor.a);
}
