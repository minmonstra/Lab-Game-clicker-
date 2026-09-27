using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lab_2
{
    //текущий сесия
    internal class GameSession
    {
        private Enemy currentEnemy;
        private readonly CEnemyTemplateList templates;
        private readonly Dictionary<string, int> spawnCounts; // ключ — имя шаблона, значение — сколько раз был создан(= lvl)

        public Player Player
        {
            get { return Player; }
            private set { Player = value; }
        }
        public Enemy CurrentEnemy
        {
            get { return currentEnemy; }
            private set { currentEnemy = value; }
        }

        public GameSession(CEnemyTemplateList templates)
        {
            this.templates = templates;
            spawnCounts = new Dictionary<string, int>();
            Player = new Player();
        }

        //создание рандомного противника с учетом лвл
        public Enemy SpawnNextEnemy()
        {
            CEnemyTemplate template = templates.GetRandomTemplate();

            if (template == null)
                return null;

            int level = spawnCounts.TryGetValue(template.Name, out int count) ? count : 0;

            CurrentEnemy = new Enemy(template, level);
            spawnCounts[template.Name] = level + 1;

            return CurrentEnemy;
        }
         public bool AttackEnemy() // метод атаки противника
        {
            if (CurrentEnemy == null)
                return false;

            bool died = CurrentEnemy.TakeDamage(Player.DealDamage(), out BigNumber reward);

            if (died)
            {
                Player.AddGold(reward); //если повержен возращаем золото и спавним нового
                SpawnNextEnemy();
            }

            return died;
        }
    }
}
