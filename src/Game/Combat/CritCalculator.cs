namespace IdleTowerDefense.Game.Combat
{
    public sealed class CritCalculator
    {
        public bool RollCrit(float critChance, float roll)
        {
            return roll <= critChance;
        }

        public float ApplyCrit(float baseDamage, bool isCrit, float critRatio)
        {
            return isCrit ? baseDamage * critRatio : baseDamage;
        }
    }
}
