using Lab_2.Сферы;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{
    public class CPlayer
    {
        //хранят непостредсвенно значения, состояние
        private readonly double DamageModifier = 10;
        private readonly double UpgradeModifier = 1.7;
 
        public int Lvl { get; private set; } = 1;
        public BigNumber Gold { get; private set; } = new BigNumber("0");
        public BigNumber BaseDamage { get; private set; } = new BigNumber("1");
        public BigNumber Damage
        {
            get
            {
                double m = 1.0;
                foreach (CActiveBonus b in activeBonuses) m *= b.DamageMultiplier;
                return BaseDamage.Multiply(m);
            }
        }
        public BigNumber UpgradeCost { get; private set; } = new BigNumber("10");
        
    
        public void AddGold(BigNumber amount)
        {
            Gold = Gold + amount;
        }


        private void RecalculateStats()
        {
            CalculateTotalDamage();
            CalculateNextUpgradeCost();
            Lvl++;
        }
      

        public BigNumber DealDamage()
        {
            return Damage;  
        }


        private BigNumber CalculateNextUpgradeCost()
        {
            UpgradeCost = UpgradeCost.Multiply(UpgradeModifier*Lvl);
            return UpgradeCost;
        }


        private BigNumber CalculateTotalDamage()
        {
            BaseDamage = BaseDamage.Multiply(DamageModifier);
            return BaseDamage;
        }


        public bool TryUpgrade()
        {
            if (!TrySpendGold(UpgradeCost))
                return false;

            RecalculateStats();
            return true;
        }


        private bool TrySpendGold(BigNumber amount) 
        {
            if (Gold.CompareTo(amount) >= 0)
            {
                Gold = Gold - amount;
                return true;
            }
            else
            {
                return false;
            }
        }


        //обработка для сфер

        private CCountdownTimer cooldownTimer = new CCountdownTimer(0);
        private double baseCooldown = 1.0;
        private List<CActiveBonus> activeBonuses = new List<CActiveBonus>();

        public int CooldownLvl { get; private set; } = 1;     // отдельно от Lvl: Lvl усиливает врагов
        public BigNumber CooldownUpgradeCost { get; private set; } = new BigNumber("10");
        public IReadOnlyList<CActiveBonus> ActiveBonuses { get { return activeBonuses; } }

        public bool CanClick { get { return cooldownTimer.getTime() <= 0; } }
        public double GetCooldownRemaining() { return cooldownTimer.getTime(); }

        public double GetCooldown()
        {
            double result = baseCooldown;
            foreach (CActiveBonus b in activeBonuses) result *= b.CooldownMultiplier;
            return Math.Max(0.1, result);
        }

        public void StartCooldown() { cooldownTimer = new CCountdownTimer(GetCooldown()); }

        public void AddBonus(CActiveBonus bonus) { activeBonuses.Add(bonus); }

        public void Update(double delta)
        {
            cooldownTimer.update(delta);
            for (int i = activeBonuses.Count - 1; i >= 0; i--)
                if (activeBonuses[i].Update(delta))
                    activeBonuses.RemoveAt(i);
        }

        public bool TryUpgradeCooldown()
        {
            if (!TrySpendGold(CooldownUpgradeCost))
                return false;
            baseCooldown = Math.Max(0.1, baseCooldown * 0.85);
            CooldownUpgradeCost = CooldownUpgradeCost.Multiply(2);
            CooldownLvl++;
            return true;
        }

        public PlayerData GetData() => new PlayerData
        {
            Lvl = Lvl,
            Gold = Gold.ToString(),
            BaseDamage = BaseDamage.ToString(),
            UpgradeCost = UpgradeCost.ToString(),
            CooldownLvl = CooldownLvl,
            CooldownUpgradeCost = CooldownUpgradeCost.ToString(),
            BaseCooldown = baseCooldown
        };

        public void Restore(PlayerData d)
        {
            Lvl = d.Lvl;
            Gold = new BigNumber(d.Gold);
            BaseDamage = new BigNumber(d.BaseDamage);
            UpgradeCost = new BigNumber(d.UpgradeCost);
            CooldownLvl = d.CooldownLvl;
            CooldownUpgradeCost = new BigNumber(d.CooldownUpgradeCost);
            baseCooldown = d.BaseCooldown;
        }


    }
}
