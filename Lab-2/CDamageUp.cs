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
    internal class CDamageUp : CCollectable
    {
        private double damageModifier;
        private Duration duration = new Duration(TimeSpan.FromSeconds(5));
        public CDamageUp(Point position, double size, double lifetime, double speedModifier)
            : base(position, size, lifetime)
        {
            this.damageModifier = speedModifier;
            sprite.Fill = Brushes.Red;   // свой цвет, чтобы отличать бонус
        }

        public override bool onClick(Player player, CController controller, Point mousePosition)
        {

            if (isMouseOnObject(mousePosition) == false)
                return false;
            player.AddBonus(new CActiveBonus($"Урон ×{damageModifier}", damageModifier, 1.0, duration));
            return true;
        }

    }
}
