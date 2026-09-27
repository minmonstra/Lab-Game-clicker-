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
        private readonly Dictionary<string, int> spawnCounts;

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
    }
}