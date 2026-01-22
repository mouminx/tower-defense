using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Core;
using IdleTowerDefense.Game.Entities;

namespace IdleTowerDefense.Game.Entities.Enemies
{
    public sealed class Enemy : IEntity
    {
        public EntityId Id { get; }
        public Vector2 Position { get; set; }
        public EnemyStats Stats { get; }
        public float CurrentHealth { get; set; }
        public IEnemyBehavior Behavior { get; }
        public string ArchetypeId { get; }
        public float RangedCooldown { get; set; }
        public float SlowTimer { get; set; }
        public float SlowMultiplier { get; set; } = 1.0f;
        public bool IsTouchingTower { get; set; }
        public float ContactTimer { get; set; }
        public float CritTextTimer { get; set; }

        public Enemy(EntityId id, Vector2 position, EnemyStats stats, IEnemyBehavior behavior, string archetypeId)
        {
            Id = id;
            Position = position;
            Stats = stats;
            CurrentHealth = stats.MaxHealth;
            Behavior = behavior;
            ArchetypeId = archetypeId;
            RangedCooldown = 0.0f;
            SlowTimer = 0.0f;
        }

        public void Tick(RunContext context, float dt)
        {
            Behavior.Tick(this, context, dt);
        }

        public float GetMoveSpeed()
        {
            return SlowTimer > 0.0f ? Stats.MoveSpeed * SlowMultiplier : Stats.MoveSpeed;
        }

        public void UpdateTimers(float dt)
        {
            if (SlowTimer > 0.0f)
            {
                SlowTimer -= dt;
                if (SlowTimer < 0.0f)
                {
                    SlowTimer = 0.0f;
                }
            }
        }
    }
}
