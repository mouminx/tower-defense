using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Core;

namespace IdleTowerDefense.Game.Entities.Enemies.Behaviors
{
    public sealed class RangedApproachBehavior : IEnemyBehavior
    {
        private readonly float _attackRange;

        public RangedApproachBehavior(float attackRange)
        {
            _attackRange = attackRange;
        }

        public void Tick(Enemy enemy, RunContext context, float dt)
        {
            if (_attackRange <= 0.0f)
            {
                return;
            }

            var target = context.World.PlayerTower.Position;
            var toTarget = target - enemy.Position;
            float distSq = toTarget.LengthSquared();
            float desired = _attackRange * _attackRange;
            if (distSq > desired)
            {
                enemy.Position += toTarget.Normalized() * enemy.GetMoveSpeed() * dt;
            }
        }
    }
}
