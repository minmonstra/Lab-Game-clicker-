using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows;
using System.Windows.Controls;


namespace Lab_2.Сферы
{
    internal class CDamageUp : CCollectable
    {
        private double damageModifier;
        private double duration = 5.0;
        public CDamageUp(Point position, double size, double lifetime, double damageModifier, double duration)
            : base(position, size, lifetime)
        {
            this.damageModifier = damageModifier;
            sprite.Fill = Brushes.Red;   // свой цвет, чтобы отличать бонус
        }
        public override string Name => "урона";

        public override bool onClick(CPlayer player, CController controller, Point mousePosition)
        {

            if (isMouseOnObject(mousePosition) == false)
                return false;
            player.AddBonus(new CActiveBonus($"Урон ×{damageModifier}", damageModifier, 1.0, duration));
            return true;
        }

    }
}
