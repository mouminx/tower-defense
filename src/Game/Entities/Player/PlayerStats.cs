namespace IdleTowerDefense.Game.Entities.Player
{
    public sealed class PlayerStats
    {
        public float MaxHealth { get; set; } = 100.0f;
        public float Damage { get; set; } = 5.0f;
        public float CritChance { get; set; } = 0.1f;
        public float CritRatio { get; set; } = 1.5f;
        public int MoneyPerKill { get; set; } = 1;
        public float FireRate { get; set; } = 1.0f;
        public float Range { get; set; } = 6.5f;
    }
}
