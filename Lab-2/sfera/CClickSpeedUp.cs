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
    internal class CClickSpeedUp : CCollectable
    {
    
        private double duration = 5.0;
        private double cooldownMultiplier = 0.5; // уменьшение времени перезарядки на 50%
        public CClickSpeedUp(Point position, double size, double lifetime, double cooldownMultiplier, double duration)
            : base(position, size, lifetime)
        {
            this.cooldownMultiplier = cooldownMultiplier;
            this.duration = duration;
            sprite.Fill = Brushes.Pink;   // свой цвет, чтобы отличать бонус
        }
        public override string Name => "перезарядки";
        public override bool onClick(CPlayer player, CController controller, Point mousePosition)
        {
             
            if (isMouseOnObject(mousePosition) == false)
                return false;
            player.AddBonus(new CActiveBonus("Перезарядка", 1.0, cooldownMultiplier, duration));
            return true;
        }
    }
}
