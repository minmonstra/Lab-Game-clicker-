using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{

    public interface IEnemy
    {
        string Name { get; }
        string IconName { get; }
        BigNumber MaxHitPoints { get; }
        BigNumber CurrentHitPoints { get; }
        BigNumber GoldReward { get; }
        bool IsDead { get; }
        bool TakeDamage(BigNumber damage, out BigNumber goldReward);

        //для гоблина
        bool IsExpired { get; }
        void Update(double deltaTime);


        event SceneEventEnemy takedamage;
        event SceneEventEnemy enemydie;
        event SceneEventEnemy enemygoout;
    }
}
