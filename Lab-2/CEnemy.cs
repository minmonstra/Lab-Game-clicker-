using Lab_2;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{
    public abstract class CEnemy : IEnemy
    {
        public string Name { get; private set; }
        public string IconName { get; private set; }
        public BigNumber MaxHitPoints { get; private set; }
        public BigNumber CurrentHitPoints { get; protected set; }
        public BigNumber GoldReward { get; private set; }
        public bool IsDead { get; private set; }

        protected CEnemy(CEnemyTemplate template, int level)
        {
            Name = template.Name;
            IconName = template.IconName;
            MaxHitPoints = ApplyModifier(new BigNumber(template.BaseLife.ToString()), template.LifeModifier, level);
            CurrentHitPoints = MaxHitPoints;
            GoldReward = ApplyModifier(new BigNumber(template.BaseGold.ToString()), template.GoldModifier, level);
            IsDead = false;
        }

        private static BigNumber ApplyModifier(BigNumber value, double modifier, int times)
        {
            BigNumber result = value;
            for (int i = 0; i < times; i++)
                result = result.Multiply(modifier);
            return result;
        }

        protected void Die()
        {
            IsDead = true;
            CurrentHitPoints = new BigNumber("0");
        }

        public virtual bool TakeDamage(BigNumber damage, out BigNumber goldReward)
        {
            goldReward = new BigNumber("0");
            if (IsDead)
                return false;

            if (CurrentHitPoints.CompareTo(damage) <= 0)
            {
                Die();
                goldReward = GoldReward;
                return true;
            }

            CurrentHitPoints = CurrentHitPoints - damage;
            return false;
        }
    }

    public class CNormalEnemy : CEnemy
    {
        public CNormalEnemy(CEnemyTemplate template, int level) : base(template, level) { }
    }
}