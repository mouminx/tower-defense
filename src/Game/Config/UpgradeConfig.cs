namespace IdleTowerDefense.Game.Config
{
    public sealed class UpgradeConfig
    {
        public string Id { get; set; } = "damage";
        public string Name { get; set; } = "Damage +1";
        public int BaseCost { get; set; } = 5;
        public float CostMultiplier { get; set; } = 1.15f;
        public float Value { get; set; } = 1.0f;
    }
}
