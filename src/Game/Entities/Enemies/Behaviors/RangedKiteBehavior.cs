using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Core;

namespace IdleTowerDefense.Game.Entities.Enemies.Behaviors
{
    public sealed class RangedKiteBehavior : IEnemyBehavior
    {
        private readonly float _preferredRange;

        public RangedKiteBehavior(float preferredRange)
        {
            _preferredRange = preferredRange;
        }

        public void Tick(Enemy enemy, RunContext context, float dt)
        {
            var target = context.World.PlayerTower.Position;
            var toTarget = target - enemy.Position;
            float distSq = toTarget.LengthSquared();
            float desired = _preferredRange * _preferredRange;

            if (distSq > desired)
            {
                enemy.Position += toTarget.Normalized() * enemy.Stats.MoveSpeed * dt;
            }
            else if (distSq < desired * 0.8f)
            {
                enemy.Position -= toTarget.Normalized() * enemy.Stats.MoveSpeed * dt;
            }
        }
    }
}
