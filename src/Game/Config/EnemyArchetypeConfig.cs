namespace IdleTowerDefense.Game.Config
{
    public sealed class EnemyArchetypeConfig
    {
        public string Id { get; set; } = "minor";
        public float MaxHealth { get; set; } = 10.0f;
        public float Damage { get; set; } = 1.0f;
        public float MoveSpeed { get; set; } = 1.0f;
        public int Reward { get; set; } = 1;
        public string Behavior { get; set; } = "BasicChase";
    }
}
