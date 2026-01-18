namespace IdleTowerDefense.Game.Combat.StatusEffects
{
    public sealed class Slow : IStatusEffect
    {
        private float _remainingSeconds;
        public float SlowMultiplier { get; }

        public Slow(float durationSeconds, float slowMultiplier)
        {
            _remainingSeconds = durationSeconds;
            SlowMultiplier = slowMultiplier;
        }

        public bool IsExpired => _remainingSeconds <= 0.0f;

        public void Apply(float dt)
        {
            _remainingSeconds -= dt;
        }
    }
}
