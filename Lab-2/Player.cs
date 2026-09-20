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
    }
}
