using System;
using System.Collections.Generic;
using System.Windows;

namespace Lab_2
{
    internal class CController // класс, управляющий собираемыми объектами
    {
        private List<CCollectable> objects;   
        double spawnRate;
        double time;
        Random rng;
        
        double minLifetime;
        double maxLifetime;
   
        double minSpriteSize;
        double maxSpriteSize;
        Size sceneSize;

        

        public CController(double spawnRate, ulong startTime, Size sceneSize)
        {
            rng = new Random();
            objects = new List<CCollectable>();
            this.spawnRate = spawnRate;
            time = startTime;
            this.sceneSize = sceneSize;
             
            minLifetime = 1;
            maxLifetime = 5;
            minSpriteSize = 20;
            maxSpriteSize = 30;
        }

 
        public void SpawnObject(double duration)
        {
            double lifetime = duration;
            double size = rng.NextDouble() * (maxSpriteSize - minSpriteSize) + minSpriteSize;
            double x = size / 2 + rng.NextDouble() * (sceneSize.Width - size);
            double y = size / 2 + rng.NextDouble() * (sceneSize.Height - size);
            Point position = new Point(x, y);
            double roll = rng.NextDouble();
            
            CCollectable obj;

            if (roll < 0.4) obj = new CGoldGiver(position, size, lifetime, 0.1);
            else if (roll < 0.7) obj = new CDamageUp(position, size, lifetime, 2.0, 10.0);
            else obj = new CClickSpeedUp(position, size, lifetime, 0.7, 10.0);
            objects.Add(obj);
        }

        public bool mouseClick(Point mousePosition, Player player)
        {
            for (int i = objects.Count - 1; i >= 0; i--)
            {
                if (objects[i].onClick(player, this, mousePosition))
                {
                    destroyObject(objects[i]);
                    return true;
                }
            }
            return false;
        }
    
        public List<CCollectable> getObjects() { return objects; }
        public void destroyObject(CCollectable obj)
        {
            objects.Remove(obj);
        }

         
        public void update(double delta)
        {
            time += delta;
            if (time >= spawnRate)
            {
                SpawnObject(10.0);
                time = 0;
            }
            for (int i = objects.Count - 1; i >= 0; i--)
            {
                if (objects[i].updateLifetime(delta))
                {
                    destroyObject(objects[i]);
                }
            }
        }
    }
}