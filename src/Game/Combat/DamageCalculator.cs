namespace IdleTowerDefense.Game.Combat
{
    public sealed class DamageCalculator
    {
        public float CalculateBaseDamage(float attackDamage, float multiplier)
        {
            return attackDamage * multiplier;
        }
    }
}
