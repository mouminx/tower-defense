using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Entities;

namespace IdleTowerDefense.Game.Entities.Player
{
    public sealed class PlayerTower : IEntity
    {
        public EntityId Id { get; }
        public Vector2 Position { get; set; }
        public PlayerStats Stats { get; }
        public TowerTargeting Targeting { get; }
        public TowerWeapon Weapon { get; }

        public PlayerTower(EntityId id, Vector2 position, PlayerStats stats, TowerTargeting targeting, TowerWeapon weapon)
        {
            Id = id;
            Position = position;
            Stats = stats;
            Targeting = targeting;
            Weapon = weapon;
        }
    }
}
