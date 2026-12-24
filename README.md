# BEYOND THE ROAD - An Interactive Car Journey Through Egypt
IT381 Computer Graphics project - C# / OpenTK 4.8.2 / .NET 8 / OpenGL 3.3 Core (versions taken from the course brief, section 3).

One red sports saloon (modelled on the supplied Porsche Panamera side view, with AMG-style wheels from the wheel photo)
drives through four scenes: **1 Open Road, 2 Traffic Control, 3 Giza Pyramids, 4 Minia University (Faculty of Computers and Information)**.
Everything is drawn with OpenGL primitives, per-vertex colours and a vertex-shader transformation pipeline. No textures, no game engine.

## Run
```
dotnet --version        # 8.x
dotnet restore
dotnet run -c Release
```
Needs a graphics driver with OpenGL 3.3+. Shaders are copied next to the executable (relative paths).

## Controls
| Key | Action |
|---|---|
| Right / Left arrow | raise / lower target speed (0-120 km/h, gradual) |
| Space | pause / resume (freezes traffic timers, cars, pedestrians, particles) |
| R | reset current scene (car stops, scene state restarts) |
| D | light / dark mode (smooth 1.2 s blend, edge-detected) |
| 1 2 3 4 | switch scene (fade transition) |
| Esc | exit |

Scene switch policy: theme, car, speed and target speed are kept; the new scene restarts its own distance/timers.

## Structure
```
Core/      Game (window + loop), SceneManager (+fade), InputManager, TimeManager (deltaTime)
Graphics/  Shader, Renderer2D (VAO/VBO, matrix stack), Shapes (DrawLine/DrawCircle/DrawEllipse + primitives),
           Transformations (translate/rotate/scale/reflect/shear matrices), Colors
Objects/   Car (ONE shared model), CarController (ONE shared physics), Props, ParticleSystem
Scenes/    OpenRoad, Traffic, Pyramids, University (+ SceneBase, IScene/GameContext)
Systems/   ThemeManager (day/night), TrafficSystem (light state machine + rules)
UI/        HUD, TextRenderer, FontData (generated bitmap font -> triangles)
Shaders/   basic.vert, basic.frag
tools/     gen_font.py (generates UI/FontData.cs from DejaVu Sans Bold)
docs/      COMPLIANCE.md (requirement matrix), REPORT_NOTES.md
```

## Honest notes
* The project was written in an environment without the .NET SDK, so it was **not compiled or run there**. Expect to fix a few
  compile errors on first build; see docs/COMPLIANCE.md for what is verified and what is NOT TESTED.
* Sphinx and the campus gate are approximations (no photos supplied). The faculty facade follows the supplied photo.
* Text uses ASCII only: the em dash in "EGYPTIAN HERITAGE - GIZA PYRAMIDS" is drawn as a hyphen. The Arabic faculty name on the sign is pre-shaped pixel runs.
* Font: DejaVu Sans Bold (DejaVu Fonts License, free to redistribute). No other external assets.
* Reference photos were used as design guidance only; none is loaded at run time.
