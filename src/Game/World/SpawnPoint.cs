using IdleTowerDefense.Engine;

namespace IdleTowerDefense.Game.World
{
    public sealed class SpawnPoint
    {
        public Vector2 Position { get; }

        public SpawnPoint(Vector2 position)
        {
            Position = position;
        }
    }
}
