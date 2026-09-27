using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{
    internal class Enemy
    {
        private string name;
        private BigNumber maxHitpoint;
        private BigNumber currentHitpoint;
        private BigNumber goldReward;
        private bool isDead;
        private IconItem icon;
        
        public string Name
        {
            get { return name; }
            private set { name = value; }
        }

        public BigNumber MaxHitpoint
        {
            get { return maxHitpoint; }
            private set { maxHitpoint = value; }
        }
        public BigNumber CurrentHitpoint
        {
            get { return maxHitpoint; }
            private set { maxHitpoint = value; }
        }

        public BigNumber GoldReward
        {
            get { return goldReward; }
            private set { goldReward = value; }
        }
        public bool IsDead
        {
            get { return isDead; }
            private set { isDead = value; }
        }

        public IconItem Icon
        {
            get { return icon; }
            private set { icon = value; }
        }
    }
}
