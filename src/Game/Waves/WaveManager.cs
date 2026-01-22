using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Core;
using IdleTowerDefense.Game.Entities;
using IdleTowerDefense.Game.Entities.Enemies;
using GameWorld = IdleTowerDefense.Game.World.World;

namespace IdleTowerDefense.Game.Waves
{
    public sealed class WaveManager
    {
        private readonly EnemyFactory _factory;
        private readonly DifficultyScaler _scaler;
        private float _spawnTimer;
        private int _spawned;
        private WaveDefinition _current;

        public WaveManager(EnemyFactory factory, DifficultyScaler scaler)
        {
            _factory = factory;
            _scaler = scaler;
        }

        public void StartWave(WaveDefinition definition)
        {
            _current = definition;
            _spawnTimer = 0.0f;
            _spawned = 0;
        }

        public void Update(RunContext context, float dt)
        {
            if (_current == null)
            {
                return;
            }

            _spawnTimer -= dt;
            if (_spawnTimer > 0.0f)
            {
                return;
            }

            if (_spawned >= _current.SpawnCount)
            {
                return;
            }

            _spawnTimer = _current.SpawnInterval;
            SpawnEnemy(context.World, context.Random);
            _spawned++;
        }

        private void SpawnEnemy(GameWorld world, RandomService random)
        {
            if (world.SpawnPoints.Count == 0)
            {
                return;
            }

            int index = random.NextInt(0, world.SpawnPoints.Count);
            var spawn = world.SpawnPoints[index];
            var enemy = _factory.Create(new EntityId(world.Enemies.Count + 1), spawn.Position, _current.EnemyArchetypeId, random);
            world.Enemies.Add(enemy);
        }
    }
}
