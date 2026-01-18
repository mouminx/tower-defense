namespace IdleTowerDefense.Game.Combat.StatusEffects
{
    public interface IStatusEffect
    {
        void Apply(float dt);
        bool IsExpired { get; }
    }
}
