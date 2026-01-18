using IdleTowerDefense.Game.Core;

namespace IdleTowerDefense.Game.Entities.Enemies
{
    public interface IEnemyBehavior
    {
        void Tick(Enemy enemy, RunContext context, float dt);
    }
}
