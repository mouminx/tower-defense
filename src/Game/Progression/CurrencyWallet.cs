namespace IdleTowerDefense.Game.Progression
{
    public sealed class CurrencyWallet
    {
        public long Balance { get; private set; }

        public bool TrySpend(long amount)
        {
            if (amount <= 0 || Balance < amount)
            {
                return false;
            }

            Balance -= amount;
            return true;
        }

        public void Add(long amount)
        {
            if (amount > 0)
            {
                Balance += amount;
            }
        }
    }
}
