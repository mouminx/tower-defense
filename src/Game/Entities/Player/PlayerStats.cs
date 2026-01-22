using System.Collections.Generic;

namespace IdleTowerDefense.Game.Entities.Player
{
    public sealed class PlayerStats
    {
        public float MaxHealth { get; set; } = 100.0f;
        public float CurrentHealth { get; set; } = 100.0f;
        public float Damage { get; set; } = 10.0f;
        public float Defense { get; set; } = 0.0f;
        public float CritChance { get; set; } = 0.1f;
        public float CritRatio { get; set; } = 1.5f;
        public int MoneyPerKill { get; set; } = 1;
        public float FireRate { get; set; } = 3.0f;
        public float Range { get; set; } = 6.5f;
        public float CurrencyPerSecond { get; set; } = 0.0f;
        public float ResourceTickMultiplier { get; set; } = 1.0f;
        public float TimeScaleMultiplier { get; set; } = 1.0f;
        public float CooldownCompressionMultiplier { get; set; } = 1.0f;
        public float DamageTakenMultiplier { get; set; } = 1.0f;
        public bool HasEmergencyShield { get; set; } = false;
        public float EmergencyShieldTimer { get; set; } = 0.0f;
        public float EmergencyShieldCooldownSeconds { get; set; } = 45.0f;
        public bool HasAutoRepair { get; set; } = false;
        public float AutoRepairRate { get; set; } = 0.0f;
        public int Experience { get; set; } = 0;
        public int ExperienceToLevel { get; set; } = 5;
        public int Level { get; set; } = 1;
        public int PendingLevelUps { get; set; } = 0;
        public bool HasLattice { get; set; } = false;
        public bool HasCannon { get; set; } = false;
        public bool HasVampiric { get; set; } = false;
        public bool HasOverheal { get; set; } = false;
        public float ShieldMax { get; set; } = 0.0f;
        public float ShieldCurrent { get; set; } = 0.0f;
        public float ShieldRegenDelaySeconds { get; set; } = 3.0f;
        public float ShieldRegenRate { get; set; } = 5.0f;
        public float LifeStealPercent { get; set; } = 0.0f;
        public float OverhealRate { get; set; } = 1.0f;
        public int CannonStacks { get; set; } = 0;
        public float CannonDamageMultiplier { get; set; } = 2.5f;
        public float ChainChance { get; set; } = 0.0f;
        public float ChainDamageMultiplier { get; set; } = 0.5f;
        public float SalvageChance { get; set; } = 0.0f;
        public float ExecuteBonusDamage { get; set; } = 0.0f;
        public float ArmorPiercePercent { get; set; } = 0.0f;
        public bool HasOptimizationModule { get; set; } = false;
        public bool HasFeedbackMatrix { get; set; } = false;
        public bool HasPropagationMatrix { get; set; } = false;
        public bool HasEntropyMatrix { get; set; } = false;
        public bool HasReplicationMatrix { get; set; } = false;
        public bool HasConversionMatrix { get; set; } = false;
        public bool HasEmergencyOverride { get; set; } = false;
        public float EmergencyInvulnerableSeconds { get; set; } = 0.0f;
        public float EmergencyCooldownSeconds { get; set; } = 0.0f;
        public bool HasRecursiveFire { get; set; } = false;
        public bool HasKillDirective { get; set; } = false;
        public bool HasTemporalLock { get; set; } = false;
        public bool HasAggressionLoop { get; set; } = false;
        public bool HasPerpetualKernel { get; set; } = false;
        public bool HasSingularityKernel { get; set; } = false;
        public bool HasCoreRewriteKernel { get; set; } = false;
        public bool HasAutonomousKernel { get; set; } = false;
        public bool HasAdminKernel { get; set; } = false;
        public float OverkillToCurrencyRate { get; set; } = 0.0f;
        public float KillDirectiveMultiplier { get; set; } = 1.0015f;
        public float AggressionCooldownReduction { get; set; } = 0.05f;
        public Dictionary<string, int> Modules { get; } = new Dictionary<string, int>();
        public Dictionary<string, int> Protocols { get; } = new Dictionary<string, int>();
        public Dictionary<string, int> Nodes { get; } = new Dictionary<string, int>();
        public Dictionary<string, int> Matrices { get; } = new Dictionary<string, int>();
        public Dictionary<string, int> Kernels { get; } = new Dictionary<string, int>();
    }
}
