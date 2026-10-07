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

        public void SpawnObject()
        {
            double lifetime = rng.NextDouble() * (maxLifetime - minLifetime) + minLifetime;
            double size = rng.NextDouble() * (maxSpriteSize - minSpriteSize) + minSpriteSize;
            double x = size / 2 + rng.NextDouble() * (sceneSize.Width - size);
            double y = size / 2 + rng.NextDouble() * (sceneSize.Height - size);
            Point position = new Point(x, y);
            double roll = rng.NextDouble();
            CCollectable obj;

            if (roll < 0.5)
                obj = new CGoldGiver(position, size, lifetime);
            else if (roll < 0.65)
                obj = new CSpawnRateChanger(position, size, lifetime, 0.8);
            else if (roll < 0.8)
                obj = new CLifetimeChanger(position, size, lifetime, 1.2);
            else
                obj = new CClickSpeedUp(position, size, lifetime, 1.25);
            objects.Add(obj);
        }

       

        public void mouseClick(Point mousePosition, Player player)
        {
            for (int i = objects.Count - 1; i >= 0; i--)
            {
                if (objects[i].onClick(player, this, mousePosition))
                {
                    destroyObject(objects[i]);
                    break;
                }
            }
        }
        public void changeSpawnRate(double modifier)
        {
            spawnRate *= modifier;

            // границы, чтобы интервал не стал нулевым или слишком большим
            if (spawnRate < 0.2) spawnRate = 0.2;
            if (spawnRate > 5) spawnRate = 5;
        }

        public void changeLifetime(double modifier)
        {
            minLifetime *= modifier;
            maxLifetime *= modifier;

            // общие границы для обоих значений
            minLifetime = Math.Clamp(minLifetime, 0.5, 10);
            maxLifetime = Math.Clamp(maxLifetime, 0.5, 10);

            // максимум не должен быть меньше минимума
            if (maxLifetime < minLifetime)
                maxLifetime = minLifetime;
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
                SpawnObject();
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
        public void destroyObjects()
        {
            objects.Clear();
        }
    }
}