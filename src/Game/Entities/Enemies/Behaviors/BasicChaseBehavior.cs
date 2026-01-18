using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Core;

namespace IdleTowerDefense.Game.Entities.Enemies.Behaviors
{
    public sealed class BasicChaseBehavior : IEnemyBehavior
    {
        public void Tick(Enemy enemy, RunContext context, float dt)
        {
            var target = context.World.PlayerTower.Position;
            var direction = (target - enemy.Position).Normalized();
            enemy.Position += direction * enemy.Stats.MoveSpeed * dt;
        }
    }
}
