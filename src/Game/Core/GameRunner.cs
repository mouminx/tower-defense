using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Combat;
using IdleTowerDefense.Game.Entities;
using IdleTowerDefense.Game.Entities.Projectiles;
using IdleTowerDefense.Game.Progression;
using IdleTowerDefense.Game.Waves;

namespace IdleTowerDefense.Game.Core
{
    public sealed class GameRunner : IUpdatable
    {
        private readonly RunContext _context;
        private readonly WaveManager _waves;
        private readonly CombatResolver _combat;
        private readonly CurrencyWallet _wallet;
        private int _nextProjectileId;

        public GameRunner(RunContext context, WaveManager waves, CombatResolver combat, CurrencyWallet wallet)
        {
            _context = context;
            _waves = waves;
            _combat = combat;
            _wallet = wallet;
        }

        public void Update(float dt)
        {
            _context.State.ElapsedSeconds += dt;
            _context.World.PlayerTower.Weapon.Update(dt);

            _waves.Update(_context, dt);

            TryFireAtEnemy();

            for (int i = 0; i < _context.World.Enemies.Count; i++)
            {
                _context.World.Enemies[i].Tick(_context, dt);
            }

            for (int i = _context.World.Projectiles.Count - 1; i >= 0; i--)
            {
                var projectile = _context.World.Projectiles[i];
                projectile.Position += projectile.Direction * projectile.Speed * dt;
                if (!_context.World.Bounds.Contains(projectile.Position))
                {
                    _context.World.Projectiles.RemoveAt(i);
                    continue;
                }

                if (TryResolveProjectileHit(projectile))
                {
                    _context.World.Projectiles.RemoveAt(i);
                }
            }
        }

        public void OnEnemyKilled(int reward)
        {
            _wallet.Add(reward);
            _context.State.Currency = _wallet.Balance;
        }

        private void TryFireAtEnemy()
        {
            var tower = _context.World.PlayerTower;
            if (!tower.Weapon.CanFire)
            {
                return;
            }

            var target = tower.Targeting.FindTarget(tower.Position, tower.Stats.Range, _context.World.Enemies);
            if (target == null)
            {
                return;
            }

            var direction = (target.Position - tower.Position).Normalized();
            var projectile = tower.Weapon.Fire(new EntityId(++_nextProjectileId), tower.Position, direction, 12.0f, tower.Stats.Damage, tower.Stats.FireRate);
            _context.World.Projectiles.Add(projectile);
        }

        private bool TryResolveProjectileHit(Projectile projectile)
        {
            const float hitRadius = 0.3f;
            float hitRadiusSq = hitRadius * hitRadius;

            for (int i = _context.World.Enemies.Count - 1; i >= 0; i--)
            {
                var enemy = _context.World.Enemies[i];
                var delta = enemy.Position - projectile.Position;
                if (delta.LengthSquared() > hitRadiusSq)
                {
                    continue;
                }

                _combat.ApplyProjectileHit(enemy, projectile, _context);
                if (enemy.CurrentHealth <= 0.0f)
                {
                    _context.World.Enemies.RemoveAt(i);
                    OnEnemyKilled(enemy.Stats.Reward);
                }

                return true;
            }

            return false;
        }
    }
}
