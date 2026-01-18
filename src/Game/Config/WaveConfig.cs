namespace IdleTowerDefense.Game.Config
{
    public sealed class WaveConfig
    {
        public int WaveIndex { get; set; }
        public float DurationSeconds { get; set; } = 10.0f;
        public int SpawnCount { get; set; } = 10;
        public float SpawnInterval { get; set; } = 1.0f;
        public string EnemyArchetypeId { get; set; } = "minor";
    }
}
