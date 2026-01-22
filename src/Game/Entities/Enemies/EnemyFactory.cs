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

        public Enemy Create(EntityId id, Vector2 position, string archetypeId, Engine.RandomService random = null, float healthMultiplier = 1.0f, float damageMultiplier = 1.0f, float speedMultiplier = 1.0f, int rewardBonus = 0)
        {
            if (!_archetypes.TryGetValue(archetypeId, out var config))
            {
                config = new EnemyArchetypeConfig();
            }

            float baseDamage = config.Damage;
            if (config.DamageMin > 0.0f && config.DamageMax >= config.DamageMin)
            {
                baseDamage = random != null ? random.NextFloat(config.DamageMin, config.DamageMax) : (config.DamageMin + config.DamageMax) * 0.5f;
            }

            var stats = new EnemyStats
            {
                MaxHealth = config.MaxHealth * healthMultiplier,
                Damage = baseDamage * damageMultiplier,
                Defense = config.Defense,
                MoveSpeed = config.MoveSpeed * speedMultiplier,
                Reward = config.Reward + rewardBonus,
                XpReward = config.XpReward,
                AttackRange = config.AttackRange,
                FireRate = config.FireRate,
                ProjectileSpeed = config.ProjectileSpeed
            };

            IEnemyBehavior behavior = config.Behavior == "RangedApproach"
                ? new RangedApproachBehavior(config.AttackRange)
                : config.Behavior == "RangedKite"
                    ? new RangedKiteBehavior(config.AttackRange)
                    : new BasicChaseBehavior();

            return new Enemy(id, position, stats, behavior, config.Id);
        }
    }
}
