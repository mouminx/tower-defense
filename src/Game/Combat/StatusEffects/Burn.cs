namespace IdleTowerDefense.Game.Combat.StatusEffects
{
    public sealed class Burn : IStatusEffect
    {
        private float _remainingSeconds;
        private readonly float _damagePerSecond;

        public Burn(float durationSeconds, float damagePerSecond)
        {
            _remainingSeconds = durationSeconds;
            _damagePerSecond = damagePerSecond;
        }

        public bool IsExpired => _remainingSeconds <= 0.0f;

        public void Apply(float dt)
        {
            _remainingSeconds -= dt;
        }

        public float TickDamage(float dt)
        {
            return _damagePerSecond * dt;
        }
    }
}
