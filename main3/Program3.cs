using System;
using System.Formats.Tar;

namespace main3
{
    class Program3
    {
        static void Main(string[] args)
        {
            Potion potion1 = new Potion("Огненный шар", 6, "Fire");
            Potion potion2 = new Potion("Ледяной шар", 5, "Ice");
            Potion potion3 = new Potion("Земляной шар", 2, "Earth");
            Potion potion4 = new Potion("Воздушный шар", 3, "Wind");

            Console.WriteLine("==========================================");

            potion1.IsFireType();
            potion2.IsFireType();
            potion3.IsFireType();
            potion4.IsFireType();

            Console.WriteLine("==========================================");

            potion1.HightPowerPotion();
            potion2.HightPowerPotion();
            potion3.HightPowerPotion();
            potion4.HightPowerPotion();

            Console.WriteLine("===========================================");

            Potion myPotion = new Potion("Огненный шар", 10, "Fire");
            myPotion.ApplyRandomEffect();
            Console.WriteLine();
            myPotion.Drink();
            myPotion.DrinkPotion();
        }
    }   
} 