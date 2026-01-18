using System.Collections.Generic;
using IdleTowerDefense.Game.Config;
using IdleTowerDefense.Game.Entities.Player;

namespace IdleTowerDefense.Game.Progression
{
    public sealed class UpgradeManager
    {
        private readonly List<Upgrade> _upgrades;

        public UpgradeManager(IEnumerable<UpgradeConfig> configs)
        {
            _upgrades = new List<Upgrade>();
            foreach (var config in configs)
            {
                _upgrades.Add(new Upgrade(config.Id, config.Name, config.BaseCost, config.CostMultiplier, config.Value));
            }
        }

        public IReadOnlyList<Upgrade> Upgrades => _upgrades;

        public bool TryPurchase(Upgrade upgrade, CurrencyWallet wallet, PlayerStats stats)
        {
            int cost = upgrade.GetCost();
            if (!wallet.TrySpend(cost))
            {
                return false;
            }

            ApplyUpgrade(upgrade, stats);
            upgrade.LevelUp();
            return true;
        }

        private static void ApplyUpgrade(Upgrade upgrade, PlayerStats stats)
        {
            switch (upgrade.Id)
            {
                case "damage":
                    stats.Damage += upgrade.Value;
                    break;
                case "firerate":
                    stats.FireRate += upgrade.Value;
                    break;
                case "critchance":
                    stats.CritChance += upgrade.Value;
                    break;
                case "critratio":
                    stats.CritRatio += upgrade.Value;
                    break;
                case "moneyperkill":
                    stats.MoneyPerKill += (int)upgrade.Value;
                    break;
            }
        }
    }
}
