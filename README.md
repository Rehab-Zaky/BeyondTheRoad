# 🚗 BEYOND THE ROAD - An Interactive Car Journey Through Egypt
IT381 Computer Graphics project - C# / OpenTK 4.8.2 / .NET 8 / OpenGL 3.3 Core.

## 🌟 The Story
Buckle up for a visual road trip across Egypt! Beyond The Road follows a single red sports saloon as it cruises through four handcrafted 2D worlds built from scratch with OpenGL.

Starting on a tranquil open highway, the journey shifts into a busy traffic control zone where rules and signals matter. From there, the road climbs toward the timeless Giza Pyramids under a shifting day/night sky, before finally arriving at Minia University — Faculty of Computers and Information, where the car smoothly brakes at the entrance and celebrates the destination.

Every scene shares the same car model and physics controller, while the environment reacts dynamically with pulsing sun rays, swaying trees, spinning AC fans, waving flags, walking pedestrians, scrolling parallax ridges, and road dust particles.

## 📸 Scene-by-Scene Gallery

### 🛣️ 1. Open Road
<p align="center">
  <img src="screenshots/1.png" width="32%" />
  <img src="screenshots/2.png" width="32%" />
  <img src="screenshots/3.png" width="32%" />
</p>
<p align="center"><i>Cruising the open highway with parallax ridges, clouds and sky transitions.</i></p>

---

### 🚦 2. Traffic Control
<p align="center">
  <img src="screenshots/4.png" width="48%" />
  <img src="screenshots/5.png" width="48%" />
</p>
<p align="center">
  <img src="screenshots/6.png" width="48%" />
  <img src="screenshots/7.png" width="48%" />
</p>
<p align="center"><i>Traffic light state machine, rules and dynamic vehicles.</i></p>

---

### 🏜️ 3. Giza Pyramids
<p align="center">
  <img src="screenshots/8.png" width="32%" />
  <img src="screenshots/9.png" width="32%" />
  <img src="screenshots/10.png" width="32%" />
</p>
<p align="center"><i>Giza Pyramids under shifting day/night themes.</i></p>

---

### 🎓 4. Minia University — Faculty of Computers & Information
<p align="center">
  <img src="screenshots/11.png" width="48%" />
  <img src="screenshots/12.png" width="48%" />
</p>
<p align="center">
  <img src="screenshots/13.png" width="48%" />
  <img src="screenshots/14.png" width="48%" />
</p>
<p align="center">
  <img src="screenshots/15.png" width="60%" />
</p>
<p align="center"><i>Photo-reconstructed faculty facade, Arabic/English sign, flags, spinning AC fans and arrival banner.</i></p>

---

## 🚀 Run
`bash
dotnet --version        # 8.x
dotnet restore
dotnet run -c Release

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

