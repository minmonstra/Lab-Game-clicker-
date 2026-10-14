using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{
    public class EnemyFactory
    {
        public static IEnemy CreateEnemy(string typeName, params object[] args)
        {
            var type = Assembly.GetExecutingAssembly()
                               .GetTypes()
                               .FirstOrDefault(t => t.Name == typeName);

            if (type == null)
                throw new ArgumentException($"Неизвестный тип противника: {typeName}");

            return (IEnemy)Activator.CreateInstance(type, args);
        }
    }
}

 
