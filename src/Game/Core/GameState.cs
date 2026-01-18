namespace IdleTowerDefense.Game.Core
{
    public sealed class GameState
    {
        public int CurrentWave { get; set; }
        public long Currency { get; set; }
        public float ElapsedSeconds { get; set; }
    }
}
