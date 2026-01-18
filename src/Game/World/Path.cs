using System.Collections.Generic;
using IdleTowerDefense.Engine;

namespace IdleTowerDefense.Game.World
{
    public sealed class Path
    {
        public List<Vector2> Points { get; }

        public Path(IEnumerable<Vector2> points)
        {
            Points = new List<Vector2>(points);
        }
    }
}
