using System;

namespace Lab_2
{
     
    public class IconItem
    {
         
        public string Name { get; set; }
  
        public string ImagePath { get; set; }

        public IconItem(string name, string imagePath)
        {
            Name = name;
            ImagePath = imagePath;
        }
    }
}
