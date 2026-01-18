namespace IdleTowerDefense.Game.Waves
{
    public sealed class WaveDefinition
    {
        public int WaveIndex { get; }
        public float DurationSeconds { get; }
        public int SpawnCount { get; }
        public float SpawnInterval { get; }
        public string EnemyArchetypeId { get; }

        public WaveDefinition(int waveIndex, float durationSeconds, int spawnCount, float spawnInterval, string enemyArchetypeId)
        {
            WaveIndex = waveIndex;
            DurationSeconds = durationSeconds;
            SpawnCount = spawnCount;
            SpawnInterval = spawnInterval;
            EnemyArchetypeId = enemyArchetypeId;
        }
    }
}
