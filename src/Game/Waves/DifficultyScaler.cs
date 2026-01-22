namespace IdleTowerDefense.Game.Waves
{
    public sealed class DifficultyScaler
    {
        public float GetHealthMultiplier(int waveIndex)
        {
            return 1.0f + waveIndex * 0.12f + waveIndex * waveIndex * 0.01f;
        }

        public float GetDamageMultiplier(int waveIndex)
        {
            return 1.0f + waveIndex * 0.08f + waveIndex * waveIndex * 0.008f;
        }

        public float GetSpawnMultiplier(int waveIndex)
        {
            return 1.0f + waveIndex * 0.04f;
        }
    }
}
