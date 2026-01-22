using IdleTowerDefense.Engine;

namespace IdleTowerDefense.Game.Entities
{
    public sealed class XPOrb
    {
        public Vector2 Position { get; set; }
        public float Value { get; }
        public float DelaySeconds { get; }
        public float AgeSeconds { get; set; }
        public float Speed { get; set; }
        public int ColorIndex { get; }

        public XPOrb(Vector2 position, float value, float delaySeconds, int colorIndex)
        {
            Position = position;
            Value = value;
            DelaySeconds = delaySeconds;
            AgeSeconds = 0.0f;
            Speed = 0.0f;
            ColorIndex = colorIndex;
        }
    }
}
