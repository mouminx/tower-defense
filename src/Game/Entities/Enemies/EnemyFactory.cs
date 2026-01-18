using System.Collections.Generic;
using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Config;
using IdleTowerDefense.Game.Entities;
using IdleTowerDefense.Game.Entities.Enemies.Behaviors;

namespace IdleTowerDefense.Game.Entities.Enemies
{
    public sealed class EnemyFactory
    {
        private readonly Dictionary<string, EnemyArchetypeConfig> _archetypes;

        public EnemyFactory(IEnumerable<EnemyArchetypeConfig> archetypes)
        {
            _archetypes = new Dictionary<string, EnemyArchetypeConfig>();
            foreach (var archetype in archetypes)
            {
                _archetypes[archetype.Id] = archetype;
            }
        }

        public Enemy Create(EntityId id, Vector2 position, string archetypeId)
        {
            if (!_archetypes.TryGetValue(archetypeId, out var config))
            {
                config = new EnemyArchetypeConfig();
            }

            var stats = new EnemyStats
            {
                MaxHealth = config.MaxHealth,
                Damage = config.Damage,
                MoveSpeed = config.MoveSpeed,
                Reward = config.Reward
            };

            IEnemyBehavior behavior = config.Behavior == "RangedKite"
                ? new RangedKiteBehavior(6.0f)
                : new BasicChaseBehavior();

            return new Enemy(id, position, stats, behavior);
        }
    }
}
