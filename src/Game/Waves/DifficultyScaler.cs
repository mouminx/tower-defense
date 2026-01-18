namespace IdleTowerDefense.Game.Waves
{
    public sealed class DifficultyScaler
    {
        public float GetHealthMultiplier(int waveIndex)
        {
            return 1.0f + waveIndex * 0.05f;
        }

        public float GetDamageMultiplier(int waveIndex)
        {
            return 1.0f + waveIndex * 0.03f;
        }

        public float GetSpawnMultiplier(int waveIndex)
        {
            return 1.0f + waveIndex * 0.04f;
        }
    }
}
