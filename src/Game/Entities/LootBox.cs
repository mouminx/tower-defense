using IdleTowerDefense.Engine;

namespace IdleTowerDefense.Game.Entities
{
    public sealed class LootBox
    {
        public enum LootTier
        {
            Node,
            Module,
            Matrix,
            Protocol,
            Kernel
        }

        public Vector2 Position { get; set; }
        public LootTier Tier { get; }
        public string Name { get; }
        public float PulseSeconds { get; set; }
        public int ColorSeed { get; }

        public LootBox(Vector2 position, LootTier tier, string name, int colorSeed)
        {
            Position = position;
            Tier = tier;
            Name = name;
            PulseSeconds = 0.0f;
            ColorSeed = colorSeed;
        }
    }
}
