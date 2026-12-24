using BeyondTheRoad.Core;
using BeyondTheRoad.Graphics;
using BeyondTheRoad.Objects;
using BeyondTheRoad.Systems;
using BeyondTheRoad.UI;

namespace BeyondTheRoad.Scenes
{
    /// <summary>Everything shared by all scenes: ONE car, ONE controller, ONE theme, ONE clock.</summary>
    public sealed class GameContext
    {
        public Renderer2D R;
        public TextRenderer Text;
        public TimeManager Time;
        public ThemeManager Theme;
        public Car Car;
        public CarController Ctl;
        public ParticleSystem Dust;
        public const float CarScreenX = 560f;   // car stays here, the world scrolls
        public const float GroundY = 78f;        // y of the road surface where the car wheels touch
    }

    public interface IScene
    {
        string Name { get; }
        /// <summary>Called on entry. Scene-specific state resets here; speed/theme are preserved.</summary>
        void Enter(GameContext g);
        void Reset(GameContext g);
        void Update(GameContext g, float dt);
        void Draw(GameContext g);
        /// <summary>Extra HUD lines/warnings (traffic state, destination banner...).</summary>
        void DrawOverlay(GameContext g);
    }
}
