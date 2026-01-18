namespace IdleTowerDefense.Game.Core
{
    public sealed class OfflineProgression
    {
        public void Apply(GameState state, long secondsAway, long incomePerSecond, long maxReward)
        {
            long reward = incomePerSecond * secondsAway;
            if (reward > maxReward)
            {
                reward = maxReward;
            }

            state.Currency += reward;
        }
    }
}
