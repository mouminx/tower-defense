using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Entities.Enemies;

namespace IdleTowerDefense.Game.Entities.Player
{
    public sealed class TowerTargeting
    {
        public Enemy FindTarget(Vector2 origin, float range, System.Collections.Generic.List<Enemy> enemies)
        {
            Enemy best = null;
            float bestDistSq = range * range;

            for (int i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                float distSq = (enemy.Position - origin).LengthSquared();
                if (distSq <= bestDistSq)
                {
                    bestDistSq = distSq;
                    best = enemy;
                }
            }

            return best;
        }
    }
}
