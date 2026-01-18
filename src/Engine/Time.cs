namespace IdleTowerDefense.Engine
{
    public sealed class Time
    {
        public float DeltaSeconds { get; private set; }
        public float ElapsedSeconds { get; private set; }
        public float TimeScale { get; private set; } = 1.0f;

        public void Step(float rawDeltaSeconds)
        {
            DeltaSeconds = rawDeltaSeconds * TimeScale;
            ElapsedSeconds += DeltaSeconds;
        }

        public void SetTimeScale(float scale)
        {
            TimeScale = scale < 0.0f ? 0.0f : scale;
        }
    }
}
