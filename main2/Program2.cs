using System;
using System.Collections.Generic;
using System.Linq;

namespace main2
{
    class Program2
    {
        public static void Main()
        {
            List<string> scheduler = new List<string>();

            while (true)
            {
                ShowMenu();

                Console.Write("Выберите действие: ");
                if(!int.TryParse(Console.ReadLine(), out int choise))
                {
                    Console.WriteLine("Ошибка, введите число!!");
                    continue;
                }

                switch (choise)
                {
                    case 1: AddCase(scheduler); break;
                    case 2: MarkTheCase(scheduler); break;
                    case 3: ShowAllCases(scheduler); break;
                    case 4: InsertOnTop(scheduler); break;
                    case 5: return;
                    default:
                        Console.WriteLine("Выберите действие от 1 до 5");
                        break;
                }

                Pause();
            }
        }

        public static void ShowMenu()
        {
            Console.WriteLine("====Menu====");
            Console.WriteLine("1. Add case");
            Console.WriteLine("2. Cancel case as completed(remove)");
            Console.WriteLine("3. Show all case");
            Console.WriteLine("4. Insert urgent metter to the top of the list");
            Console.WriteLine("5. Exit");
        }

        public static void Pause()
        {
            Console.WriteLine("Нажмите любую клавишу чтобы продолжить...");
            Console.ReadKey();
        }

        public static void AddCase(List<string> scheduler)
        {
            Console.WriteLine("Напишите какое дело хитите добавить:");
            string casee = Console.ReadLine();
            if (!string.IsNullOrEmpty(casee))
            {
                scheduler.Add(casee);
                Console.WriteLine($"Дело успешно добавлено: {casee}");
            }
            else
            {
                Console.WriteLine("Ошибка, поле не может быть пустым");
            }
        }

        public static void MarkTheCase(List<string> scheduler)
        {
            Console.WriteLine("==Дела которые можно удалить:==");
            for(int i = 0;  i < scheduler.Count; i++) 
            {
                Console.WriteLine($"{i}: {scheduler[i]}");
            }

            Console.WriteLine("Введите НОМЕР дела для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int index))
            {
                if (index >= 0 && index < scheduler.Count)
                {
                    string removed = scheduler[index];
                    scheduler.RemoveAt(index);
                    Console.WriteLine($"Дело '{removed}' удалено!");
                }
            }
        }

        public static void ShowAllCases(List<string> scheduler)
        {
            Console.WriteLine("====Все дела====");
            if (scheduler != null && scheduler.Count == 0)
            {
                Console.WriteLine("Ошибка, список дел пуст!!");
            }
            else
            {
                for (int i = 0; i < scheduler.Count; i++)
                {
                    Console.WriteLine($"{i}: {scheduler[i]}");
                }
            }
        }

        public static void InsertOnTop(List<string> scheduler)
        {
            Console.WriteLine("Введите срочное дело(оно будет добавлено в начало списка)");
            string caseeUrgent = Console.ReadLine();

            if (!string.IsNullOrEmpty(caseeUrgent))
            {
                scheduler.Insert(0, caseeUrgent);
                Console.WriteLine($"Дело {caseeUrgent} успешно добавлено в начало списка");
            }
            else
            {
                Console.WriteLine("Ошибка, поле не может быть пустым!");
            }
        }
    }
}