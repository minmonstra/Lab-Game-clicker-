using System.Collections.Generic;
using System.Text.Json;
using System.IO;

namespace Lab_2
{
    public class CEnemyTemplateList
    {
        private readonly Random random = new Random();
        private List<CEnemyTemplate> enemies = new List<CEnemyTemplate>();
        public int Count => enemies.Count;
        public void LoadFromJson(string path)
        {
            enemies = JsonSerializer.Deserialize<List<CEnemyTemplate>>(File.ReadAllText(path))
                      ?? new List<CEnemyTemplate>();
        }
        void normalizeChances() //нормализация шансов выбора объектов, сумма шансов  
                                 
        {
             
            double sum = 0;
            for (int i = 0; i < enemies.Count; i++)
                sum += enemies[i].SpawnChance;
            for (int i = 0; i < enemies.Count; i++)
                enemies[i].SetSpawnChance(enemies[i].SpawnChance / sum);
        }
        CEnemyTemplate findByChance(double chance)  //поиск объекта по выпавшей вероятности 
        {
            double sum = 0;
            for (int i = 0; i < enemies.Count; i++)
            {
                sum += enemies[i].SpawnChance;
                if (sum >= chance) return enemies[i];
            }
            return null;
        }

        public CEnemyTemplate GetRandomTemplate()
        {
            if (enemies.Count == 0)
                return null;

            normalizeChances();
            double chance = random.NextDouble();
            return findByChance(chance);
        }

    }
   }
    

