using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Entities;
using IdleTowerDefense.Game.Entities.Projectiles;

namespace IdleTowerDefense.Game.Entities.Player
{
    public sealed class TowerWeapon
    {
        private float _cooldown;

        public bool CanFire => _cooldown <= 0.0f;

        public void Update(float dt)
        {
            _cooldown -= dt;
        }

        public Projectile Fire(EntityId id, Vector2 position, Vector2 direction, float projectileSpeed, float damage, float fireRate, bool isCannon)
        {
            _cooldown = 1.0f / (fireRate < 0.1f ? 0.1f : fireRate);
            return new Projectile(id, position, direction, projectileSpeed, damage, isCannon);
        }
    }
}
