using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{
    internal class Player
    {
        //хранят непостредсвенно значения, состояние
        private int lvl;
        private BigNumber gold;
        private BigNumber damage;
        private double damageModifier;
        private BigNumber upgradeCost;
        private double upgradeModifier;

        //свойства контролируют изменения
        public int Lvl
        {
            get { return lvl; }
            private set { lvl = value; }
        }

        public BigNumber Gold
        {
            get { return gold; }
            private set { gold = value; }
        }

        public BigNumber Damage
        {
            get { return damage; }
            private set { damage = value; }
        }

        public double DamageModifier
        {
            get { return damageModifier; }
            private set { damageModifier = value; }
        }

        public BigNumber UpgradeCost
        {
            get { return upgradeCost; }
            private set { upgradeCost = value; }
        }

        public double UpgradeModifier
        {
            get { return upgradeModifier; }
            private set { upgradeModifier = value; }
        }
        public Player()
        {
            Lvl = 1;
            Gold = new BigNumber("0");
            Damage = new BigNumber("1");
            UpgradeCost = new BigNumber("10");
            DamageModifier = 1.5;
            UpgradeModifier = 2.0;
        }


        //для дробных модификаторов 
        private BigNumber DoubleModifier(BigNumber value, double modifier)
        {
            int numerator = (int)(modifier * 10);
            int denominator = 10;

            return (value * new BigNumber(numerator.ToString()))/ new BigNumber(denominator.ToString());

          
        }
        public void AddGold(BigNumber amount)
        {
            Gold = Gold + amount;
        }

        private void RecalculateStats()
        {
            if (lvl == 1)
            {
                Damage = new BigNumber("1");
                upgradeCost = new BigNumber("10");
            }
            else
            {
                Damage = new BigNumber((Damage * new BigNumber(damageModifier.ToString())).ToString());
                upgradeCost = new BigNumber((upgradeCost * new BigNumber(upgradeModifier.ToString())).ToString());
            }
            lvl++;
        }
   
       public BigNumber DealDamage()
        {
            return Damage;  
        }


        private BigNumber CalculateNextUpgradeCost()
        {
            upgradeCost=new BigNumber((upgradeCost * new BigNumber(upgradeModifier.ToString())).ToString());
            return upgradeCost;
        }
        private BigNumber CalculateTotalDamage()
        {
            Damage=new BigNumber((Damage * new BigNumber(damageModifier.ToString())).ToString());
            return Damage;
        }

        public bool TryUpgrade()
        {
            if (!TrySpendGold(UpgradeCost))
                return false;

            Lvl++;

            CalculateNextUpgradeCost();
            CalculateTotalDamage();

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
    }
}
