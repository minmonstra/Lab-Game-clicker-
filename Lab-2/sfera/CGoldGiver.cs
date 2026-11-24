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
    internal class CGoldGiver : CCollectable
    {
        private double goldPercent;

        public CGoldGiver(Point position, double size, double lifetime, double goldPercent)
            : base(position, size, lifetime)
        {
            this.goldPercent = goldPercent;
            sprite.Fill = Brushes.Gold;
        }
        public override string Name => "золота";

        public override bool onClick(CPlayer player, CController controller, Point mousePosition)
        {
            if (isMouseOnObject(mousePosition) == false)
                return false;
            player.AddGold(player.UpgradeCost.Multiply(goldPercent));
            return true;
        }
    }
}