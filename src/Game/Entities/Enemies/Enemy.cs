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

        public Enemy(EntityId id, Vector2 position, EnemyStats stats, IEnemyBehavior behavior)
        {
            Id = id;
            Position = position;
            Stats = stats;
            CurrentHealth = stats.MaxHealth;
            Behavior = behavior;
        }

        public void Tick(RunContext context, float dt)
        {
            Behavior.Tick(this, context, dt);
        }
    }
}
