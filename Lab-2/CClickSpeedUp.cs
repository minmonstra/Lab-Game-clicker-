using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows;
using System.Windows.Controls;

namespace Lab_2
{
    internal class CClickSpeedUp : CCollectable
    {
        private double speedModifier;
        private Duration duration = new Duration(TimeSpan.FromSeconds(5));
        private double cooldownMultiplier = 0.5; // уменьшение времени перезарядки на 50%
        public CClickSpeedUp(Point position, double size, double lifetime, double speedModifier)
            : base(position, size, lifetime)
        {
            this.speedModifier = speedModifier;
            sprite.Fill = Brushes.Pink;   // свой цвет, чтобы отличать бонус
        }

        public override bool onClick(Player player, CController controller, Point mousePosition)
        {
             
            if (isMouseOnObject(mousePosition) == false)
                return false;
            player.AddBonus(new CActiveBonus("Перезарядка", 1.0, cooldownMultiplier, duration));
            return true;
        }
    }
}
