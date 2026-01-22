namespace IdleTowerDefense.Game.Entities.Enemies
{
    public sealed class EnemyStats
    {
        public float MaxHealth { get; set; } = 10.0f;
        public float Damage { get; set; } = 1.0f;
        public float Defense { get; set; } = 0.0f;
        public float MoveSpeed { get; set; } = 2.0f;
        public int Reward { get; set; } = 1;
        public int XpReward { get; set; } = 1;
        public float AttackRange { get; set; } = 0.0f;
        public float FireRate { get; set; } = 0.0f;
        public float ProjectileSpeed { get; set; } = 0.0f;
    }
}
