using IdleTowerDefense.Engine;

namespace IdleTowerDefense.Game.Entities
{
    public sealed class CritPopup
    {
        public Vector2 Position { get; set; }
        public float AgeSeconds { get; set; }
        public float DurationSeconds { get; }

        public CritPopup(Vector2 position, float durationSeconds)
        {
            Position = position;
            DurationSeconds = durationSeconds;
            AgeSeconds = 0.0f;
        }
    }
}
