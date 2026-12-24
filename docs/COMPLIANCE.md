# Compliance matrix (IT381 brief) - status legend: IMPLEMENTED (in code) / VERIFIED (actually executed) / NOT TESTED

Nothing in C# could be compiled or run where this was written (no .NET SDK, package install blocked). Only the traffic rule
logic was verified, by a Python port of the same algorithm (see bottom). Everything else is IMPLEMENTED but NOT TESTED.

| # | Requirement | Where | Status |
|---|---|---|---|
| 1 | >=4 primitive types | Points: Props.Stars, OpenRoadScene.DrawSpeckle. Lines: Shapes.DrawLine (thin), car door lines, course lines. Line Strip: Shapes.LineStrip (pyramid ridge, speedometer arc). Line Loop: Shapes.Ring/EllipseOutline/RectOutline. Triangles: Shapes.Triangle/Quad/Rect. Triangle Strip: Props.Ridge, Shapes.Annulus. Triangle Fan: DrawCircle/DrawEllipse/Fan | IMPLEMENTED / NOT TESTED |
| 2 | Line, Circle, Ellipse functions | Graphics/Shapes.cs DrawLine, DrawCircle, DrawEllipse (reused everywhere) | IMPLEMENTED |
| 3 | Vertex colour attribute -> vertex shader -> fragment shader | Vertex struct (Renderer2D.cs), location 1 in basic.vert, vColor in basic.frag; gradients: Shapes.RectV, car headlight beam, sky | IMPLEMENTED |
| 4 | >=4 transformations in the vertex shader | Translate: all objects. Rotate: Car.DrawWheel, Props.SunMoon rays, UniversityScene.DrawAC, HUD needle. Scale: sun pulse (SunMoon), Cloud, crossing pedestrian (TrafficScene). Reflect: Props.Pedestrian, Props.OtherCar (ReflectX). Shear: Props.Tree/Palm/Grass, UniversityScene.DrawFlag. Matrices: Graphics/Transformations.cs; applied via `uModel` in basic.vert | IMPLEMENTED |
| 5 | deltaTime animation | TimeManager (seconds, clamped), every Update(dt) | IMPLEMENTED |
| 6 | >=3 controls | arrows, Space, R, D, 1-4, Esc | IMPLEMENTED |
| 7 | >=6 objects, 3 moving at different speeds | listed in each scene's class comment (e.g. Open Road: far hills x0.05, near hills x0.15, trees x0.7, road x1, clouds, oncoming car 260 u/s) | IMPLEMENTED |
| 8 | Class structure + comments | see README | IMPLEMENTED |
| 9 | >=2 own additions | intelligent traffic rules (TrafficSystem), dust particles (ParticleSystem), smooth speed/brake model, day/night blend, destination system, HUD/speedometer | IMPLEMENTED |
| 10 | Git with commits from every member | not done here: initialise the repo yourselves and commit per member | NOT DONE |

Bonus candidates: parallax, alpha gradients/lighting glow, day/night transition, particles, HUD, resize (letter-boxed), cleanup (Dispose).
No audio implemented.

## Traffic rules (documented rule for violations)
Red: speed capped on the stopping curve v=sqrt(2ad) so the car stops 4 units before the stop line; user input cannot exceed the cap.
Yellow: if stopping needs more than HardDecel (380 u/s^2) the car is committed and may clear the junction, else it brakes.
Violation = attempt: red light, car within 260 units of the line, user holds Right arrow; counted once per red phase, warning shown, crossing still prevented.
A pedestrian on the zebra also forces a stop (even on green).

## Verification actually performed
* Brace/bracket balance of all .cs files: PASS.
* Python port of the traffic algorithm + car model, 360 combinations of speed target (120/80/40), start speed (0/60/110) and light phase offset: 0 crossings on red except "committed" yellow cases. Peak deceleration occurs only in the last ~3 km/h creep.
* Font generation and Arabic shaping preview: PASS (tools/arabic_preview.png).
* dotnet build, runtime, screenshots, resize, all key tests, visual comparison with references: **NOT TESTED**.
