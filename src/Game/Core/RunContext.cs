using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Config;
using GameWorld = IdleTowerDefense.Game.World.World;

namespace IdleTowerDefense.Game.Core
{
    public sealed class RunContext
    {
        public GameState State { get; }
        public BalanceConfig Balance { get; }
        public GameWorld World { get; }
        public RandomService Random { get; }
        public EventBus Events { get; }

        public RunContext(GameState state, BalanceConfig balance, GameWorld world, RandomService random, EventBus events)
        {
            State = state;
            Balance = balance;
            World = world;
            Random = random;
            Events = events;
        }
    }
}
