using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Core;
using IdleTowerDefense.Game.Entities;
using IdleTowerDefense.Game.Entities.Enemies;
using IdleTowerDefense.Game.World;

namespace IdleTowerDefense.Game.Waves
{
    public sealed class ContinuousSpawner
    {
        private readonly EnemyFactory _factory;
        private readonly DifficultyScaler _scaler;
        private float _spawnTimer;
        private int _nextId;

        public float SpawnIntervalSeconds { get; set; } = 0.6f;
        public float DifficultyStepSeconds { get; set; } = 10.0f;
        public string ArchetypeId { get; set; } = "minor";

        public ContinuousSpawner(EnemyFactory factory, DifficultyScaler scaler)
        {
            _factory = factory;
            _scaler = scaler;
        }

        public void Update(RunContext context, float dt)
        {
            _spawnTimer -= dt;
            if (_spawnTimer > 0.0f)
            {
                return;
            }

            _spawnTimer = SpawnIntervalSeconds;
            SpawnEnemy(context);
        }

        private void SpawnEnemy(RunContext context)
        {
            var world = context.World;
            if (world.SpawnPoints.Count == 0)
            {
                return;
            }

            int tier = (int)(context.State.ElapsedSeconds / DifficultyStepSeconds);
            float healthMult = _scaler.GetHealthMultiplier(tier);
            float damageMult = _scaler.GetDamageMultiplier(tier);
            float speedMult = 1.0f;
            int rewardBonus = tier / 5;

            int index = context.Random.NextInt(0, world.SpawnPoints.Count);
            var spawn = world.SpawnPoints[index];
            string archetype = ChooseArchetype(context);
            var enemy = _factory.Create(new EntityId(++_nextId), spawn.Position, archetype, context.Random, healthMult, damageMult, speedMult, rewardBonus);
            world.Enemies.Add(enemy);
        }

        private string ChooseArchetype(RunContext context)
        {
            int tier = (int)(context.State.ElapsedSeconds / DifficultyStepSeconds);
            if (tier < 2)
            {
                return "minor";
            }

            float roll = context.Random.NextFloat();
            if (roll < 0.15f)
            {
                return "ranged";
            }

            if (roll < 0.45f)
            {
                return "runner";
            }

            return "minor";
        }
    }
}
