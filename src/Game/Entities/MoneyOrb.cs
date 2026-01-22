using IdleTowerDefense.Engine;

namespace IdleTowerDefense.Game.Entities
{
    public sealed class MoneyOrb
    {
        public Vector2 Position { get; set; }
        public int Value { get; }
        public float DelaySeconds { get; }
        public float AgeSeconds { get; set; }
        public float Speed { get; set; }

        public MoneyOrb(Vector2 position, int value, float delaySeconds)
        {
            Position = position;
            Value = value;
            DelaySeconds = delaySeconds;
            AgeSeconds = 0.0f;
            Speed = 0.0f;
        }
    }
}
