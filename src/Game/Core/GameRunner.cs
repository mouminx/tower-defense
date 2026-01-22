using System;
using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Combat;
using IdleTowerDefense.Game.Entities;
using IdleTowerDefense.Game.Entities.Player;
using IdleTowerDefense.Game.Entities.Projectiles;
using IdleTowerDefense.Game.Progression;
using IdleTowerDefense.Game.Waves;

namespace IdleTowerDefense.Game.Core
{
    public sealed class GameRunner : IUpdatable
    {
        public float DebugDamageMultiplier { get; set; } = 1.0f;
        private readonly RunContext _context;
        private readonly ContinuousSpawner _spawner;
        private readonly CombatResolver _combat;
        private readonly CurrencyWallet _wallet;
        private int _nextProjectileId;
        private const float TowerHurtboxRadius = 0.5f;
        private float _timeSinceTowerDamaged;
        private float _cannonCooldown;
        private readonly System.Collections.Generic.List<XPOrb> _xpOrbs;
        private readonly System.Collections.Generic.List<MoneyOrb> _moneyOrbs;
        private readonly System.Collections.Generic.List<Sparkle> _sparkles;
        private readonly System.Collections.Generic.List<CritPopup> _critPopups;
        private readonly System.Collections.Generic.List<EnemyDeathParticle> _deathParticles;
        private readonly System.Collections.Generic.List<LootBox> _lootBoxes;
        private Engine.Vector2 _moneyTargetWorld;
        private bool _moneyFlashRequested;
        private bool _healthFlashRequested;
        private float _currencyAccumulator;
        private float _entropyTimer;
        private int _attackCounter;
        private readonly System.Collections.Generic.List<float> _feedbackTimers;
        private readonly System.Collections.Generic.List<float> _aggressionTimers;
        private int _decayedFeedbackStacks;
        private int _decayedAggressionStacks;
        private readonly float _baseSpawnInterval;
        public bool IsPaused { get; private set; }
        public System.Collections.Generic.IReadOnlyList<XPOrb> XPOrbs => _xpOrbs;
        public System.Collections.Generic.IReadOnlyList<MoneyOrb> MoneyOrbs => _moneyOrbs;
        public Engine.Vector2 MoneyTargetWorld => _moneyTargetWorld;
        public System.Collections.Generic.IReadOnlyList<Sparkle> Sparkles => _sparkles;
        public System.Collections.Generic.IReadOnlyList<LootBox> LootBoxes => _lootBoxes;
        public System.Collections.Generic.IReadOnlyList<CritPopup> CritPopups => _critPopups;
        public System.Collections.Generic.IReadOnlyList<EnemyDeathParticle> DeathParticles => _deathParticles;

        public GameRunner(RunContext context, ContinuousSpawner spawner, CombatResolver combat, CurrencyWallet wallet)
        {
            _context = context;
            _spawner = spawner;
            _combat = combat;
            _wallet = wallet;
            _xpOrbs = new System.Collections.Generic.List<XPOrb>();
            _moneyOrbs = new System.Collections.Generic.List<MoneyOrb>();
            _sparkles = new System.Collections.Generic.List<Sparkle>();
            _lootBoxes = new System.Collections.Generic.List<LootBox>();
            _critPopups = new System.Collections.Generic.List<CritPopup>();
            _deathParticles = new System.Collections.Generic.List<EnemyDeathParticle>();
            _feedbackTimers = new System.Collections.Generic.List<float>();
            _aggressionTimers = new System.Collections.Generic.List<float>();
            _baseSpawnInterval = _spawner.SpawnIntervalSeconds;
        }

        public void Update(float dt)
        {
            UpdateXpOrbs(dt);
            UpdateMoneyOrbs(dt);
            UpdateSparkles(dt);
            UpdateLootBoxes(dt);
            UpdateCritPopups(dt);
            UpdateDeathParticles(dt);
            UpdateEnemyProjectiles(dt);

            if (IsPaused)
            {
                return;
            }

            var stats = _context.World.PlayerTower.Stats;
            UpdateTimers(dt, stats);
            ApplyPassiveCurrency(dt, stats);
            ApplyEntropyTick(dt, stats);
            _spawner.SpawnIntervalSeconds = _baseSpawnInterval * (stats.HasSingularityKernel ? 0.75f : 1.0f);

            _context.State.ElapsedSeconds += dt;
            _context.World.PlayerTower.Weapon.Update(dt);
            _cannonCooldown -= dt;

            _spawner.Update(_context, dt);

            TryFireAtEnemy();
            TryFireCannon();

            for (int i = 0; i < _context.World.Enemies.Count; i++)
            {
                var enemy = _context.World.Enemies[i];
                enemy.Tick(_context, dt);
                enemy.UpdateTimers(dt);
                ResolveTowerContact(enemy, dt);
                TryFireEnemyProjectile(enemy, dt);
                if (enemy.CritTextTimer > 0.0f)
                {
                    enemy.CritTextTimer -= dt;
                    if (enemy.CritTextTimer < 0.0f)
                    {
                        enemy.CritTextTimer = 0.0f;
                    }
                }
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

            _timeSinceTowerDamaged += dt;
            HandlePassiveRegen(dt);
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

            float fireRate = GetEffectiveFireRate();
            var direction = (target.Position - tower.Position).Normalized();
            var projectile = tower.Weapon.Fire(new EntityId(++_nextProjectileId), tower.Position, direction, 12.0f, tower.Stats.Damage * DebugDamageMultiplier, fireRate, false);
            _context.World.Projectiles.Add(projectile);

            _attackCounter++;
            if (tower.Stats.HasReplicationMatrix && _attackCounter % 8 == 0)
            {
                var extra = tower.Weapon.Fire(new EntityId(++_nextProjectileId), tower.Position, direction, 12.0f, tower.Stats.Damage * DebugDamageMultiplier, fireRate, false);
                _context.World.Projectiles.Add(extra);
            }
        }

        private void TryFireCannon()
        {
            var tower = _context.World.PlayerTower;
            if (!tower.Stats.HasCannon)
            {
                return;
            }

            if (_cannonCooldown > 0.0f)
            {
                return;
            }

            var primaryTarget = tower.Targeting.FindTarget(tower.Position, tower.Stats.Range, _context.World.Enemies);
            var cannonTarget = FindHealthiestEnemy(primaryTarget);
            if (cannonTarget == null)
            {
                return;
            }

            var direction = (cannonTarget.Position - tower.Position).Normalized();
            float cannonFireRate = Math.Max(0.1f, GetEffectiveFireRate() * 0.4f);
            var cannonProjectile = new Projectile(
                new EntityId(++_nextProjectileId),
                tower.Position,
                direction,
                10.0f,
                tower.Stats.Damage * DebugDamageMultiplier * tower.Stats.CannonDamageMultiplier,
                true);
            _context.World.Projectiles.Add(cannonProjectile);
            _cannonCooldown = 1.0f / cannonFireRate;
        }

        private Entities.Enemies.Enemy FindHealthiestEnemy(Entities.Enemies.Enemy exclude)
        {
            Entities.Enemies.Enemy best = null;
            float bestHealth = -1.0f;

            for (int i = 0; i < _context.World.Enemies.Count; i++)
            {
                var enemy = _context.World.Enemies[i];
                if (enemy == exclude)
                {
                    continue;
                }

                if (enemy.CurrentHealth > bestHealth)
                {
                    bestHealth = enemy.CurrentHealth;
                    best = enemy;
                }
            }

            return best ?? exclude;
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

                float preHealth = enemy.CurrentHealth;
                var hitResult = _combat.ApplyDamage(enemy, projectile.Damage.Amount, projectile.Damage.CanCrit, _context);
                if (hitResult.IsCrit)
                {
                    _critPopups.Add(new CritPopup(enemy.Position, 1.0f));
                    TryApplyFeedbackStack();
                }
                if (_context.World.PlayerTower.Stats.HasTemporalLock)
                {
                    ApplySlow(enemy);
                }
                ApplyLifeSteal();
                TryChainHit(enemy, projectile);
                if (enemy.CurrentHealth <= 0.0f)
                {
                    _context.World.Enemies.RemoveAt(i);
                    float overkill = Math.Max(0.0f, -enemy.CurrentHealth);
                    SpawnXpOrb(enemy.Position, ApplyRewardMultiplier(enemy.Stats.XpReward));
                    SpawnMoneyOrb(enemy.Position, ApplyRewardMultiplier(enemy.Stats.Reward));
                    ApplyConversionReward(overkill);
                    ApplyKillRewards();
                    TrySpawnLootBox(enemy.Position);
                    SpawnDeathParticles(enemy.Position);
                }

                return true;
            }

            return false;
        }

        private void ResolveTowerContact(Entities.Enemies.Enemy enemy, float dt)
        {
            var tower = _context.World.PlayerTower;
            var toEnemy = enemy.Position - tower.Position;
            float distSq = toEnemy.LengthSquared();
            float radiusSq = TowerHurtboxRadius * TowerHurtboxRadius;

            bool isTouching = distSq <= radiusSq;
            if (isTouching)
            {
                var dir = toEnemy.Normalized();
                if (dir.LengthSquared() < 0.000001f)
                {
                    dir = new Engine.Vector2(1, 0);
                }

                enemy.Position = tower.Position + dir * TowerHurtboxRadius;
            }

            if (isTouching && !enemy.IsTouchingTower)
            {
                ApplyTowerDamage(enemy.Stats.Damage);
                enemy.ContactTimer = 0.0f;
            }

            if (isTouching)
            {
                enemy.ContactTimer += dt;
                while (enemy.ContactTimer >= 1.0f)
                {
                    ApplyTowerDamage(enemy.Stats.Damage);
                    enemy.ContactTimer -= 1.0f;
                }
            }
            else
            {
                enemy.ContactTimer = 0.0f;
            }

            enemy.IsTouchingTower = isTouching;
        }

        private void ApplyTowerDamage(float amount)
        {
            var stats = _context.World.PlayerTower.Stats;
            _timeSinceTowerDamaged = 0.0f;

            if (stats.EmergencyInvulnerableSeconds > 0.0f)
            {
                return;
            }

            float damage = amount * stats.DamageTakenMultiplier;
            if (stats.HasAdminKernel)
            {
                damage *= 1.6f;
            }
            if (stats.HasLattice && stats.ShieldCurrent > 0.0f)
            {
                float shieldDamage = Math.Min(stats.ShieldCurrent, damage);
                stats.ShieldCurrent -= shieldDamage;
                damage -= shieldDamage;
            }

            if (damage > 0.0f)
            {
                float remaining = stats.CurrentHealth - damage;
                if (remaining <= 0.0f && stats.HasEmergencyOverride && stats.EmergencyCooldownSeconds <= 0.0f)
                {
                    stats.EmergencyInvulnerableSeconds = stats.HasAdminKernel ? 4.0f : 2.0f;
                    stats.EmergencyCooldownSeconds = 120.0f;
                    stats.CurrentHealth = 1.0f;
                    _healthFlashRequested = true;
                    return;
                }

                stats.CurrentHealth = remaining;
                _healthFlashRequested = true;
            }
            if (stats.CurrentHealth < 0.0f)
            {
                stats.CurrentHealth = 0.0f;
            }

            if (stats.HasEmergencyShield && stats.EmergencyShieldTimer <= 0.0f && stats.MaxHealth > 0.0f)
            {
                float healthRatio = stats.CurrentHealth / stats.MaxHealth;
                if (healthRatio <= 0.3f && stats.ShieldMax > 0.0f)
                {
                    stats.ShieldCurrent = Math.Min(stats.ShieldMax, stats.ShieldCurrent + stats.ShieldMax * 0.15f);
                    stats.EmergencyShieldTimer = stats.EmergencyShieldCooldownSeconds;
                }
            }
        }

        public void ApplyUpgrade(Action<PlayerStats> apply)
        {
            var stats = _context.World.PlayerTower.Stats;
            apply(stats);
            if (stats.PendingLevelUps > 0)
            {
                stats.PendingLevelUps -= 1;
            }

            if (stats.PendingLevelUps <= 0)
            {
                IsPaused = false;
            }
        }

        private void ApplyLifeSteal()
        {
            var stats = _context.World.PlayerTower.Stats;
            if (!stats.HasVampiric || stats.LifeStealPercent <= 0.0f)
            {
                return;
            }

            float healAmount = stats.MaxHealth * stats.LifeStealPercent;
            ApplyTowerHeal(healAmount);
        }

        private void ApplyTowerHeal(float amount)
        {
            var stats = _context.World.PlayerTower.Stats;
            float maxAllowed = stats.HasOverheal ? stats.MaxHealth * 2.0f : stats.MaxHealth;
            stats.CurrentHealth += amount;
            if (stats.CurrentHealth > maxAllowed)
            {
                stats.CurrentHealth = maxAllowed;
            }
        }

        private void HandlePassiveRegen(float dt)
        {
            var stats = _context.World.PlayerTower.Stats;
            if (stats.HasLattice && _timeSinceTowerDamaged >= stats.ShieldRegenDelaySeconds)
            {
                stats.ShieldCurrent = Math.Min(stats.ShieldMax, stats.ShieldCurrent + stats.ShieldRegenRate * dt);
            }

            if (stats.HasOverheal && _timeSinceTowerDamaged > 0.0f)
            {
                ApplyTowerHeal(stats.OverhealRate * dt);
            }

            if (stats.HasAutoRepair && stats.ShieldMax > 0.0f && stats.ShieldCurrent / stats.ShieldMax > 0.5f)
            {
                ApplyTowerHeal(stats.MaxHealth * stats.AutoRepairRate * dt);
            }
        }

        private void TryFireEnemyProjectile(Entities.Enemies.Enemy enemy, float dt)
        {
            if (enemy.Stats.FireRate <= 0.0f || enemy.Stats.AttackRange <= 0.0f)
            {
                return;
            }

            enemy.RangedCooldown -= dt;
            if (enemy.RangedCooldown > 0.0f)
            {
                return;
            }

            var tower = _context.World.PlayerTower;
            var toTower = tower.Position - enemy.Position;
            if (toTower.LengthSquared() > enemy.Stats.AttackRange * enemy.Stats.AttackRange)
            {
                return;
            }

            var direction = toTower.Normalized();
            float speed = enemy.Stats.ProjectileSpeed > 0.0f ? enemy.Stats.ProjectileSpeed : 6.0f;
            var projectile = new Projectile(
                new EntityId(++_nextProjectileId),
                enemy.Position,
                direction,
                speed,
                enemy.Stats.Damage,
                false);

            _context.World.EnemyProjectiles.Add(projectile);
            enemy.RangedCooldown = 1.0f / enemy.Stats.FireRate;
        }

        private void UpdateEnemyProjectiles(float dt)
        {
            var projectiles = _context.World.EnemyProjectiles;
            var tower = _context.World.PlayerTower;
            float hitRadiusSq = TowerHurtboxRadius * TowerHurtboxRadius;

            for (int i = projectiles.Count - 1; i >= 0; i--)
            {
                var projectile = projectiles[i];
                projectile.Position += projectile.Direction * projectile.Speed * dt;

                if (!_context.World.Bounds.Contains(projectile.Position))
                {
                    projectiles.RemoveAt(i);
                    continue;
                }

                var toTower = tower.Position - projectile.Position;
                if (toTower.LengthSquared() <= hitRadiusSq)
                {
                    ApplyTowerDamage(projectile.Damage.Amount);
                    projectiles.RemoveAt(i);
                }
            }
        }

        private float GetEffectiveFireRate()
        {
            var stats = _context.World.PlayerTower.Stats;
            float fireRate = stats.FireRate / Math.Max(0.1f, stats.CooldownCompressionMultiplier);
            if (stats.HasOptimizationModule && stats.CurrentHealth / Math.Max(1.0f, stats.MaxHealth) > 0.7f)
            {
                fireRate *= 1.2f;
            }

            int feedbackStacks = GetFeedbackStacks();
            if (feedbackStacks > 0)
            {
                fireRate *= 1.0f + 0.01f * feedbackStacks;
            }

            int aggressionStacks = GetAggressionStacks();
            if (aggressionStacks > 0)
            {
                float baseCooldown = 1.0f / Math.Max(0.1f, fireRate);
                float reduced = baseCooldown - aggressionStacks * stats.AggressionCooldownReduction;
                float effectiveCooldown = Math.Max(0.05f, reduced);
                fireRate = 1.0f / effectiveCooldown;
            }

            return fireRate;
        }

        private void TryChainHit(Entities.Enemies.Enemy origin, Projectile projectile)
        {
            var stats = _context.World.PlayerTower.Stats;
            if (stats.ChainChance <= 0.0f)
            {
                return;
            }

            if (_context.Random.NextFloat() > stats.ChainChance)
            {
                return;
            }

            var target = FindChainTarget(origin, stats.HasRecursiveFire);
            if (target == null)
            {
                return;
            }

            float multiplier = stats.HasPropagationMatrix ? 0.6f : stats.ChainDamageMultiplier;
            var result = _combat.ApplyDamage(target, projectile.Damage.Amount * multiplier, projectile.Damage.CanCrit, _context);
            if (result.IsCrit)
            {
                _critPopups.Add(new CritPopup(target.Position, 1.0f));
                TryApplyFeedbackStack();
            }
            if (stats.HasTemporalLock)
            {
                ApplySlow(target);
            }

            if (target == origin)
            {
                return;
            }

            if (target.CurrentHealth <= 0.0f)
            {
                _context.World.Enemies.Remove(target);
                float overkill = Math.Max(0.0f, -target.CurrentHealth);
                SpawnXpOrb(target.Position, ApplyRewardMultiplier(target.Stats.XpReward));
                SpawnMoneyOrb(target.Position, ApplyRewardMultiplier(target.Stats.Reward));
                ApplyConversionReward(overkill);
                ApplyKillRewards();
                TrySpawnLootBox(target.Position);
                SpawnDeathParticles(target.Position);
            }
        }

        private Entities.Enemies.Enemy FindChainTarget(Entities.Enemies.Enemy origin, bool allowSame)
        {
            Entities.Enemies.Enemy best = null;
            float bestDist = float.MaxValue;
            for (int i = 0; i < _context.World.Enemies.Count; i++)
            {
                var enemy = _context.World.Enemies[i];
                if (!allowSame && enemy == origin)
                {
                    continue;
                }

                var delta = enemy.Position - origin.Position;
                float dist = delta.LengthSquared();
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = enemy;
                }
            }

            return best;
        }

        private void ApplySlow(Entities.Enemies.Enemy enemy)
        {
            var stats = _context.World.PlayerTower.Stats;
            float duration = stats.HasAdminKernel ? 3.0f : 1.5f;
            enemy.SlowTimer = Math.Max(enemy.SlowTimer, duration);
            enemy.SlowMultiplier = 0.65f;
        }

        private void ApplyKillRewards()
        {
            var stats = _context.World.PlayerTower.Stats;
            if (stats.HasKillDirective)
            {
                stats.Damage *= stats.KillDirectiveMultiplier;
                if (stats.HasAdminKernel)
                {
                    stats.Damage *= stats.KillDirectiveMultiplier;
                }
            }

            if (stats.HasAggressionLoop)
            {
                int stacksToAdd = stats.HasAdminKernel ? 2 : 1;
                for (int i = 0; i < stacksToAdd; i++)
                {
                    _aggressionTimers.Add(3.0f);
                }
            }

            if (stats.SalvageChance > 0.0f && _context.Random.NextFloat() < stats.SalvageChance)
            {
                ApplyTowerHeal(1.0f);
            }
        }

        private void TryApplyFeedbackStack()
        {
            var stats = _context.World.PlayerTower.Stats;
            if (!stats.HasFeedbackMatrix)
            {
                return;
            }

            if (_feedbackTimers.Count < 15)
            {
                _feedbackTimers.Add(5.0f);
            }
        }

        private int GetFeedbackStacks()
        {
            int active = _feedbackTimers.Count;
            if (_context.World.PlayerTower.Stats.HasPerpetualKernel)
            {
                return active + (int)Math.Ceiling(_decayedFeedbackStacks * 0.5f);
            }

            return active;
        }

        private int GetAggressionStacks()
        {
            int active = _aggressionTimers.Count;
            if (_context.World.PlayerTower.Stats.HasPerpetualKernel)
            {
                return active + (int)Math.Ceiling(_decayedAggressionStacks * 0.5f);
            }

            return active;
        }

        private void UpdateTimers(float dt, PlayerStats stats)
        {
            for (int i = _feedbackTimers.Count - 1; i >= 0; i--)
            {
                _feedbackTimers[i] -= dt;
                if (_feedbackTimers[i] <= 0.0f)
                {
                    _feedbackTimers.RemoveAt(i);
                    if (stats.HasPerpetualKernel)
                    {
                        _decayedFeedbackStacks = Math.Min(15, _decayedFeedbackStacks + 1);
                    }
                }
            }

            for (int i = _aggressionTimers.Count - 1; i >= 0; i--)
            {
                _aggressionTimers[i] -= dt;
                if (_aggressionTimers[i] <= 0.0f)
                {
                    _aggressionTimers.RemoveAt(i);
                    if (stats.HasPerpetualKernel)
                    {
                        _decayedAggressionStacks = Math.Min(20, _decayedAggressionStacks + 1);
                    }
                }
            }

            if (stats.EmergencyInvulnerableSeconds > 0.0f)
            {
                stats.EmergencyInvulnerableSeconds -= dt;
                if (stats.EmergencyInvulnerableSeconds < 0.0f)
                {
                    stats.EmergencyInvulnerableSeconds = 0.0f;
                }
            }

            if (stats.EmergencyCooldownSeconds > 0.0f)
            {
                stats.EmergencyCooldownSeconds -= dt;
                if (stats.EmergencyCooldownSeconds < 0.0f)
                {
                    stats.EmergencyCooldownSeconds = 0.0f;
                }
            }

            if (stats.EmergencyShieldTimer > 0.0f)
            {
                stats.EmergencyShieldTimer -= dt;
                if (stats.EmergencyShieldTimer < 0.0f)
                {
                    stats.EmergencyShieldTimer = 0.0f;
                }
            }
        }

        private void ApplyPassiveCurrency(float dt, PlayerStats stats)
        {
            if (stats.CurrencyPerSecond <= 0.0f)
            {
                return;
            }

            _currencyAccumulator += stats.CurrencyPerSecond * stats.ResourceTickMultiplier * dt;
            if (_currencyAccumulator >= 1.0f)
            {
                int amount = (int)_currencyAccumulator;
                _currencyAccumulator -= amount;
                AddCurrency(amount);
                _moneyFlashRequested = true;
            }
        }

        private void ApplyEntropyTick(float dt, PlayerStats stats)
        {
            if (!stats.HasEntropyMatrix)
            {
                return;
            }

            _entropyTimer += dt;
            while (_entropyTimer >= 10.0f)
            {
                _entropyTimer -= 10.0f;
                stats.Damage *= 1.02f;
                stats.MaxHealth *= 0.99f;
                if (stats.CurrentHealth > stats.MaxHealth)
                {
                    stats.CurrentHealth = stats.MaxHealth;
                }
            }
        }

        private int ApplyRewardMultiplier(int amount)
        {
            float multiplier = _context.World.PlayerTower.Stats.HasSingularityKernel ? 1.4f : 1.0f;
            return (int)Math.Round(amount * multiplier);
        }

        private void ApplyConversionReward(float overkill)
        {
            var stats = _context.World.PlayerTower.Stats;
            if (!stats.HasConversionMatrix || stats.OverkillToCurrencyRate <= 0.0f)
            {
                return;
            }

            int reward = (int)Math.Floor(overkill * stats.OverkillToCurrencyRate);
            if (reward <= 0)
            {
                return;
            }

            AddCurrency(reward);
            _moneyFlashRequested = true;
        }

        private void UpdateXpOrbs(float dt)
        {
            var tower = _context.World.PlayerTower;
            for (int i = _xpOrbs.Count - 1; i >= 0; i--)
            {
                var orb = _xpOrbs[i];
                orb.AgeSeconds += dt;

                if (orb.AgeSeconds >= orb.DelaySeconds)
                {
                    orb.Speed += 8.0f * dt;
                    var direction = (tower.Position - orb.Position).Normalized();
                    orb.Position += direction * orb.Speed * dt;
                }

                var toTower = tower.Position - orb.Position;
                if (toTower.LengthSquared() <= 0.2f * 0.2f)
                {
                    AddExperience((int)orb.Value);
                    var offset = RandomPointInCircle(TowerHurtboxRadius);
                    _sparkles.Add(new Sparkle(tower.Position + offset, 0.45f));
                    _xpOrbs.RemoveAt(i);
                }
            }
        }

        private void UpdateMoneyOrbs(float dt)
        {
            for (int i = _moneyOrbs.Count - 1; i >= 0; i--)
            {
                var orb = _moneyOrbs[i];
                orb.AgeSeconds += dt;

                if (orb.AgeSeconds >= orb.DelaySeconds)
                {
                    orb.Speed += 10.0f * dt;
                    var direction = (_moneyTargetWorld - orb.Position).Normalized();
                    orb.Position += direction * orb.Speed * dt;
                }

                var toTarget = _moneyTargetWorld - orb.Position;
                if (toTarget.LengthSquared() <= 0.4f * 0.4f || orb.AgeSeconds > 6.0f)
                {
                    AddCurrency(orb.Value);
                    _moneyFlashRequested = true;
                    _moneyOrbs.RemoveAt(i);
                }
            }
        }

        private void UpdateSparkles(float dt)
        {
            for (int i = _sparkles.Count - 1; i >= 0; i--)
            {
                var sparkle = _sparkles[i];
                sparkle.AgeSeconds += dt;
                if (sparkle.AgeSeconds >= sparkle.LifetimeSeconds)
                {
                    _sparkles.RemoveAt(i);
                }
            }
        }

        private void UpdateCritPopups(float dt)
        {
            for (int i = _critPopups.Count - 1; i >= 0; i--)
            {
                var popup = _critPopups[i];
                popup.AgeSeconds += dt;
                if (popup.AgeSeconds >= popup.DurationSeconds)
                {
                    _critPopups.RemoveAt(i);
                }
            }
        }

        private void UpdateDeathParticles(float dt)
        {
            for (int i = _deathParticles.Count - 1; i >= 0; i--)
            {
                var particle = _deathParticles[i];
                particle.AgeSeconds += dt;
                particle.Position += particle.Velocity * dt;
                if (particle.AgeSeconds >= particle.LifetimeSeconds)
                {
                    _deathParticles.RemoveAt(i);
                }
            }
        }

        private void UpdateLootBoxes(float dt)
        {
            for (int i = 0; i < _lootBoxes.Count; i++)
            {
                _lootBoxes[i].PulseSeconds += dt;
            }
        }

        private void AddExperience(int amount)
        {
            var stats = _context.World.PlayerTower.Stats;
            stats.Experience += amount;
            while (stats.Experience >= stats.ExperienceToLevel)
            {
                stats.Experience -= stats.ExperienceToLevel;
                stats.Level += 1;
                stats.PendingLevelUps += 1;
                stats.ExperienceToLevel = (int)Math.Ceiling(stats.ExperienceToLevel * 1.07f);
                IsPaused = true;
            }
        }

        private void AddCurrency(int amount)
        {
            _wallet.Add(amount);
            _context.State.Currency = _wallet.Balance;
        }

        private void SpawnXpOrb(Engine.Vector2 position, int amount)
        {
            int colorIndex = _context.Random.NextInt(0, 4);
            _xpOrbs.Add(new XPOrb(position, amount, 0.9f, colorIndex));
        }

        private void SpawnMoneyOrb(Engine.Vector2 position, int reward)
        {
            _moneyOrbs.Add(new MoneyOrb(position, reward, 0.6f));
        }

        private void SpawnDeathParticles(Engine.Vector2 position)
        {
            int count = 10;
            for (int i = 0; i < count; i++)
            {
                float angle = _context.Random.NextFloat(0.0f, (float)(Math.PI * 2.0));
                float speed = _context.Random.NextFloat(1.5f, 4.0f);
                var velocity = new Engine.Vector2((float)Math.Cos(angle) * speed, (float)Math.Sin(angle) * speed);
                _deathParticles.Add(new EnemyDeathParticle(position, velocity, 0.5f));
            }
        }

        private void TrySpawnLootBox(Engine.Vector2 position)
        {
            if (_context.Random.NextFloat() > 0.05f)
            {
                return;
            }

            var tier = RollLootTier();
            string name = PickLootName(tier);
            int colorSeed = _context.Random.NextInt(0, int.MaxValue);
            _lootBoxes.Add(new LootBox(position, tier, name, colorSeed));
        }

        private LootBox.LootTier RollLootTier()
        {
            float roll = _context.Random.NextFloat();
            if (roll < 0.5f)
            {
                return LootBox.LootTier.Node;
            }
            if (roll < 0.75f)
            {
                return LootBox.LootTier.Module;
            }
            if (roll < 0.9f)
            {
                return LootBox.LootTier.Matrix;
            }
            if (roll < 0.97f)
            {
                return LootBox.LootTier.Protocol;
            }

            return LootBox.LootTier.Kernel;
        }

        private string PickLootName(LootBox.LootTier tier)
        {
            string[] pool = tier switch
            {
                LootBox.LootTier.Node => new[]
                {
                    "Targeting Node",
                    "Cooling Node",
                    "Reinforced Plating Node",
                    "Power Routing Node",
                    "Precision Node"
                },
                LootBox.LootTier.Module => new[]
                {
                    "Optimization Module",
                    "Chain Module",
                    "Salvage Module",
                    "Execution Module",
                    "Armor-Piercing Module"
                },
                LootBox.LootTier.Matrix => new[]
                {
                    "Feedback Matrix",
                    "Propagation Matrix",
                    "Entropy Matrix",
                    "Replication Matrix",
                    "Conversion Matrix"
                },
                LootBox.LootTier.Protocol => new[]
                {
                    "Emergency Override Protocol",
                    "Recursive Fire Protocol",
                    "Kill Directive Protocol",
                    "Temporal Lock Protocol",
                    "Aggression Loop Protocol"
                },
                LootBox.LootTier.Kernel => new[]
                {
                    "Perpetual Kernel",
                    "Singularity Kernel",
                    "Core Rewrite Kernel",
                    "Autonomous Kernel",
                    "Admin Kernel"
                },
                _ => new[] { "Targeting Node" }
            };

            int index = _context.Random.NextInt(0, pool.Length);
            return pool[index];
        }

        public void SetMoneyTargetWorld(Engine.Vector2 target)
        {
            _moneyTargetWorld = target;
        }

        public bool ConsumeMoneyFlash()
        {
            bool value = _moneyFlashRequested;
            _moneyFlashRequested = false;
            return value;
        }

        public bool TrySpendCurrency(int amount)
        {
            if (amount <= 0)
            {
                return false;
            }

            if (!_wallet.TrySpend(amount))
            {
                return false;
            }

            _context.State.Currency = _wallet.Balance;
            _moneyFlashRequested = true;
            return true;
        }

        public bool ConsumeHealthFlash()
        {
            bool value = _healthFlashRequested;
            _healthFlashRequested = false;
            return value;
        }

        public void RemoveLootBox(LootBox lootBox)
        {
            _lootBoxes.Remove(lootBox);
        }

        private Engine.Vector2 RandomPointInCircle(float radius)
        {
            float angle = (float)(_context.Random.NextFloat(0.0f, (float)(Math.PI * 2.0)));
            float r = (float)Math.Sqrt(_context.Random.NextFloat()) * radius;
            return new Engine.Vector2((float)Math.Cos(angle) * r, (float)Math.Sin(angle) * r);
        }
    }
}
