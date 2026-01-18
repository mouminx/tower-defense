namespace IdleTowerDefense.Engine
{
    public sealed class WorldBounds
    {
        public float Radius { get; }

        public WorldBounds(float radius)
        {
            Radius = radius;
        }

        public bool Contains(Vector2 position)
        {
            return position.LengthSquared() <= Radius * Radius;
        }
    }
}
