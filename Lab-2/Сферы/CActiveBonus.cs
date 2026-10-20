using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2.Сферы
    {
        internal class CActiveBonus
        {
            public string Name { get; }
            public double DamageMultiplier { get; }
            public double CooldownMultiplier { get; }
            public double Remaining { get; private set; }

            public CActiveBonus(string name, double damageMultiplier, double cooldownMultiplier, double duration)
            {
                Name = name;
                DamageMultiplier = damageMultiplier;
                CooldownMultiplier = cooldownMultiplier;
                Remaining = duration;
            }

            public bool Update(double delta)      // true, если время вышло
            {
                Remaining -= delta;
                return Remaining <= 0;
            }
        }
    }

