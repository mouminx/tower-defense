namespace IdleTowerDefense.Game.Entities.Projectiles
{
    public sealed class DamagePayload
    {
        public float Amount { get; }
        public bool CanCrit { get; }

        public DamagePayload(float amount, bool canCrit)
        {
            Amount = amount;
            CanCrit = canCrit;
        }
    }
}
