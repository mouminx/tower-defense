namespace IdleTowerDefense.Game.Core
{
    public sealed class SaveSystem
    {
        public SaveData CreateSave(GameState state, long unixSeconds)
        {
            return new SaveData
            {
                CurrentWave = state.CurrentWave,
                Currency = state.Currency,
                ElapsedSeconds = state.ElapsedSeconds,
                LastSaveUnixSeconds = unixSeconds
            };
        }

        public void Restore(GameState state, SaveData data)
        {
            state.CurrentWave = data.CurrentWave;
            state.Currency = data.Currency;
            state.ElapsedSeconds = data.ElapsedSeconds;
        }
    }
}
