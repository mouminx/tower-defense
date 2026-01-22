using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Entities;

namespace IdleTowerDefense.Game.Entities.Projectiles
{
    public sealed class Projectile : IEntity
    {
        public EntityId Id { get; }
        public Vector2 Position { get; set; }
        public Vector2 Direction { get; }
        public float Speed { get; }
        public DamagePayload Damage { get; }
        public bool IsCannon { get; }

        public Projectile(EntityId id, Vector2 position, Vector2 direction, float speed, float damage, bool isCannon)
        {
            Id = id;
            Position = position;
            Direction = direction;
            Speed = speed;
            Damage = new DamagePayload(damage, true);
            IsCannon = isCannon;
        }
    }
}
