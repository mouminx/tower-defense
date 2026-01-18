namespace IdleTowerDefense.Game.Progression
{
    public sealed class Upgrade
    {
        public string Id { get; }
        public string Name { get; }
        public int Level { get; private set; }
        public int BaseCost { get; }
        public float CostMultiplier { get; }
        public float Value { get; }

        public Upgrade(string id, string name, int baseCost, float costMultiplier, float value)
        {
            Id = id;
            Name = name;
            BaseCost = baseCost;
            CostMultiplier = costMultiplier;
            Value = value;
        }

        public int GetCost()
        {
            return (int)(BaseCost * System.Math.Pow(CostMultiplier, Level));
        }

        public void LevelUp()
        {
            Level++;
        }
    }
}
