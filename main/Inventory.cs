using System;

namespace main
{
    class Inventory
    {
        private string Name { get; }
        private string[] ArrayItem;
        private int maxItem = 20;
        private int MaxWeight = 50;
        private int currentCount = 0;
        private int currentWeight = 0;

        public Inventory(string name)
        {
            Name = name;
            ArrayItem = new string[currentCount];
        }

        public void AddItem(string item, int weight)
        {
            ArrayItem[currentCount] = item;
            currentCount++;
            currentWeight += weight;

            Console.Write("Добавлен новый предмет: ");
            for (int i = 0; i < currentCount; i++) 
            {
                Console.Write($"{i}: {ArrayItem[i]}");
            }
            Console.WriteLine();
        }

        public void RemoveItem(string item) 
        {
            
        }
    }
}