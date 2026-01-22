using IdleTowerDefense.Engine;

namespace IdleTowerDefense.Game.Entities
{
    public sealed class EnemyDeathParticle
    {
        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; }
        public float AgeSeconds { get; set; }
        public float LifetimeSeconds { get; }

        public EnemyDeathParticle(Vector2 position, Vector2 velocity, float lifetimeSeconds)
        {
            Position = position;
            Velocity = velocity;
            LifetimeSeconds = lifetimeSeconds;
            AgeSeconds = 0.0f;
        }
    }
}
