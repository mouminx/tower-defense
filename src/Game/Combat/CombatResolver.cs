using System;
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

        public bool ApplyProjectileHit(Enemy enemy, Projectile projectile, RunContext context)
        {
            var result = ApplyDamage(enemy, projectile.Damage.Amount, projectile.Damage.CanCrit, context);
            return result.IsCrit;
        }

        public HitResult ApplyDamage(Enemy enemy, float baseAmount, bool canCrit, RunContext context)
        {
            float baseDamage = _damage.CalculateBaseDamage(baseAmount, 1.0f);
            var stats = context.World.PlayerTower.Stats;
            if (stats.ExecuteBonusDamage > 0.0f && enemy.CurrentHealth / enemy.Stats.MaxHealth <= 0.3f)
            {
                baseDamage *= 1.0f + stats.ExecuteBonusDamage;
            }

            float effectiveDefense = enemy.Stats.Defense;
            if (stats.ArmorPiercePercent > 0.0f)
            {
                effectiveDefense *= Math.Max(0.0f, 1.0f - stats.ArmorPiercePercent);
            }

            bool isCrit = canCrit && _crit.RollCrit(stats.CritChance, context.Random.NextFloat());
            float finalDamage = _crit.ApplyCrit(baseDamage, isCrit, stats.CritRatio);
            finalDamage = Math.Max(0.0f, finalDamage - effectiveDefense);

            enemy.CurrentHealth -= finalDamage;
            return new HitResult(isCrit, finalDamage);
        }

        public readonly struct HitResult
        {
            public bool IsCrit { get; }
            public float Damage { get; }

            public HitResult(bool isCrit, float damage)
            {
                IsCrit = isCrit;
                Damage = damage;
            }
        }
    }
}
