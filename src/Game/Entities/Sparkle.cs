using IdleTowerDefense.Engine;

namespace IdleTowerDefense.Game.Entities
{
    public sealed class Sparkle
    {
        public Vector2 Position { get; set; }
        public float AgeSeconds { get; set; }
        public float LifetimeSeconds { get; }

        public Sparkle(Vector2 position, float lifetimeSeconds)
        {
            Position = position;
            LifetimeSeconds = lifetimeSeconds;
            AgeSeconds = 0.0f;
        }
    }
}
