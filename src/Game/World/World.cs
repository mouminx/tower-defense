using System.Collections.Generic;
using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Entities.Player;
using IdleTowerDefense.Game.Entities.Enemies;
using IdleTowerDefense.Game.Entities.Projectiles;

namespace IdleTowerDefense.Game.World
{
    public sealed class World
    {
        public WorldBounds Bounds { get; }
        public List<SpawnPoint> SpawnPoints { get; }
        public Path Path { get; }
        public PlayerTower PlayerTower { get; }
        public List<Enemy> Enemies { get; }
        public List<Projectile> Projectiles { get; }
        public List<Projectile> EnemyProjectiles { get; }

        public World(WorldBounds bounds, Path path, PlayerTower playerTower)
        {
            Bounds = bounds;
            Path = path;
            PlayerTower = playerTower;
            SpawnPoints = new List<SpawnPoint>();
            Enemies = new List<Enemy>();
            Projectiles = new List<Projectile>();
            EnemyProjectiles = new List<Projectile>();
        }
    }
}
