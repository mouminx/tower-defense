using IdleTowerDefense.Game.Core;
using IdleTowerDefense.Game.Entities.Enemies;
using IdleTowerDefense.Game.Entities.Projectiles;

namespace IdleTowerDefense.Game.Combat
{
    public sealed class CombatResolver
    {
        private readonly DamageCalculator _damage;
        private readonly CritCalculator _crit;

        public CombatResolver(DamageCalculator damage, CritCalculator crit)
        {
            _damage = damage;
            _crit = crit;
        }

        public void ApplyProjectileHit(Enemy enemy, Projectile projectile, RunContext context)
        {
            float baseDamage = _damage.CalculateBaseDamage(projectile.Damage.Amount, 1.0f);
            bool isCrit = projectile.Damage.CanCrit && _crit.RollCrit(context.World.PlayerTower.Stats.CritChance, context.Random.NextFloat());
            float finalDamage = _crit.ApplyCrit(baseDamage, isCrit, context.World.PlayerTower.Stats.CritRatio);

            enemy.CurrentHealth -= finalDamage;
        }
    }
}
