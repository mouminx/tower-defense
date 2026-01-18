namespace IdleTowerDefense.Game.Core
{
    public sealed class SaveData
    {
        public int CurrentWave { get; set; }
        public long Currency { get; set; }
        public float ElapsedSeconds { get; set; }
        public long LastSaveUnixSeconds { get; set; }
    }
}
