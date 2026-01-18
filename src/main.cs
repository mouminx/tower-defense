using System.Collections.Generic;
using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Combat;
using IdleTowerDefense.Game.Config;
using IdleTowerDefense.Game.Core;
using IdleTowerDefense.Game.Entities;
using IdleTowerDefense.Game.Entities.Enemies;
using IdleTowerDefense.Game.Entities.Player;
using IdleTowerDefense.Game.Progression;
using IdleTowerDefense.Game.Waves;
using IdleTowerDefense.Game.World;

namespace IdleTowerDefense
{
    public static class Program
    {
        public static void Main()
        {
            var engineGame = new Game();
            var random = new RandomService();
            var eventsBus = new EventBus();

            var balance = new BalanceConfig();
            var state = new GameState();

            var player = new PlayerTower(
                new EntityId(1),
                new Vector2(0, 0),
                new PlayerStats(),
                new TowerTargeting(),
                new TowerWeapon());

            var world = new World(new WorldBounds(12.0f), new Path(new List<Vector2>()), player);
            world.SpawnPoints.Add(new SpawnPoint(new Vector2(10, 0)));

            var context = new RunContext(state, balance, world, random, eventsBus);
            var factory = new EnemyFactory(new List<EnemyArchetypeConfig> { new EnemyArchetypeConfig() });
            var waves = new WaveManager(factory, new DifficultyScaler());
            var combat = new CombatResolver(new DamageCalculator(), new CritCalculator());
            var wallet = new CurrencyWallet();

            var runner = new GameRunner(context, waves, combat, wallet);
            engineGame.Scene.Add(runner);

            waves.StartWave(new WaveDefinition(0, 10.0f, 5, 1.0f, "minor"));

            // TODO: Replace with your real engine loop.
            for (int i = 0; i < 3; i++)
            {
                engineGame.Loop.Tick(1.0f / 60.0f);
            }
        }
    }
}
