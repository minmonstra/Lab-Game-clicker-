using Lab_2;
 
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{
    public delegate void SceneEventEnemy(object sender, CEnemyEventArgs e);

    public class CEnemyEventArgs : EventArgs
    {
        public BigNumber damage;
        public BigNumber gold;
        public CEnemyEventArgs(BigNumber damage, BigNumber gold)
        {
            this.damage = damage;
            this.gold = gold;
        }
    }

    public abstract class CEnemy : IEnemy  
    {

        public event SceneEventEnemy takedamage;
        public event SceneEventEnemy enemydie;
        public event SceneEventEnemy enemygoout;
        public string Name { get; private set; }
        public string IconName { get; private set; }
        public BigNumber MaxHitPoints { get; private set; }
        public BigNumber CurrentHitPoints { get; protected set; }
        public BigNumber GoldReward { get; private set; }
        public bool IsDead { get; private set; }

        public virtual bool IsExpired => false;
        public virtual void Update(double deltaTime) { }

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

        protected void OnGoOut()
        {
            enemygoout?.Invoke(this, new CEnemyEventArgs(new BigNumber("0"), new BigNumber("0")));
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

            bool killed = CurrentHitPoints.CompareTo(damage) <= 0;
            if (killed)
            {
                goldReward = GoldReward;
                Die();
            }
            else
            {
                CurrentHitPoints = CurrentHitPoints - damage;
            }

            takedamage?.Invoke(this, new CEnemyEventArgs(damage, goldReward));
            if (killed)
                enemydie?.Invoke(this, new CEnemyEventArgs(damage, goldReward));

            return killed;
        }
    }

    public class CNormalEnemy : CEnemy
    {
        public CNormalEnemy(CEnemyTemplate template, int level) : base(template, level) { }
    }


    public class CArmoredEnemy : CEnemy
    {
        private readonly double armor;
        public double Armor { get { return armor; } }
        public CArmoredEnemy(CArmoredEnemyTemplate template, int level) : base(template, level)
        {
            armor = template.Armor;
        }
        public override bool TakeDamage(BigNumber damage, out BigNumber goldReward)
        {
            BigNumber armorValue = new BigNumber(((long)armor).ToString());

            // броня вычитается из урона, но не меньше 1, иначе противника нельзя убить
            BigNumber reduced = damage.CompareTo(armorValue) > 0
                ? damage - armorValue
                : new BigNumber("1");

            return base.TakeDamage(reduced, out goldReward);
        }
    }


    public class CGoldGoblinEnemy : CEnemy
    {
        private readonly int lifeTime;
        private double elapsed;
        private bool escaped;
        public CGoldGoblinEnemy(CGoldGoblinEnemyTemplate template, int level) : base(template, level)
        {
            lifeTime = template.LifeTime;
 
        }
        public override bool IsExpired => elapsed >= lifeTime;

        public override void Update(double deltaTime)
        {
            elapsed += deltaTime;
            if (IsExpired && !escaped && !IsDead)
            {
                escaped = true;
                OnGoOut();
            }
        }

        public override bool TakeDamage(BigNumber damage, out BigNumber goldReward)
        {
            // гоблин уже убежал: урон не засчитывается, награды нет
            if (IsExpired)
            {
                goldReward = new BigNumber("0");
                return false;
            }
            return base.TakeDamage(damage, out goldReward);
        }
    }
}
   