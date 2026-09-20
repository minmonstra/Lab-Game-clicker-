using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{
    internal class Player
    {
        public int lvl { get; private set; }
        public BigNumber Gold { get; private set; }
        public BigNumber Damage { get; private set; }
        public BigNumber upgradeCost { get; private set; }
        public double damageModifier { get; private set; }
        public double upgradeModifier { get; private set; }

        public Player()
        {
            lvl = 1;
            Gold = new BigNumber("0");
            Damage = new BigNumber("1");
            upgradeCost = new BigNumber("10");
            damageModifier = 1.5;
            upgradeModifier = 2.0;
        }
        public void AddGold(BigNumber amount)
        {
            Gold = Gold + amount;
        }

        public void RecalculateStats()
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
        //доделать
        public BigNumber DealDamege()
        {
             
        }


        public BigNumber CalculateNextUpdateCost()
        {
            upgradeCost=new BigNumber((upgradeCost * new BigNumber(upgradeModifier.ToString())).ToString());
            return upgradeCost;
        }
        public BigNumber CalculateTotalDamage()
        {
            Damage=new BigNumber((Damage * new BigNumber(damageModifier.ToString())).ToString());
            return Damage;
        }

        public bool TryUpgrade()
        {
            if (!TryspendGold(upgradeCost))
                return false;

            lvl++;

            CalculateNextUpdateCost();
            CalculateTotalDamage();

            return true;
        }
        public bool TryspendGold(BigNumber amount)
        {
            if (Gold.CompareTo(amount) >= 0)
            {
                Gold = new BigNumber((Gold - amount).ToString());
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
