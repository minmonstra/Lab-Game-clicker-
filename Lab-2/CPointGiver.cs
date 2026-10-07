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
    internal class CGoldGiver : CCollectable
    {
        double pointsValue;
        // конструктор вызывает конструктор родителя
        public CGoldGiver(Point position, double size, double lifetime)
        : base(position, size, lifetime)
        {
            sprite.Fill = Brushes.BlueViolet;
            pointsValue = ((1 / this.size.Width) / lifetime) * 1000;
        }
        // переопределение функции нажатия
        public override bool onClick(Player player, CController controller,
        Point mousePosition)
        {
            if (isMouseOnObject(mousePosition) == false)
                return false;
            controller.pointsIncrease(pointsValue);
            return true;
        }
    }
}
