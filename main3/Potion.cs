using System;

namespace main3
{
    enum Effect // перечисления улучшений и ухудшений
    {
        Burning, // поджигает
        Freezing, // замораживает
        Poisoning, // отравляет
        Healing, // восстанавливает здоровье
        ManaRestore, // восстанавливает ману
        Invisibilaty, // невидимость
        SpeedBoost, // скорость
        Strenght // сила
    }
    class Potion
    {
        public string Name;              // имя
        public string Type;              // тип зелья
        public int Power;                // сила зелья
        public string Status;            // статус зелья
        public int PowerPlayer = 100;    // сила игрока
        public int HealthPlayer = 100;   // здоровье игрока
        public Effect CurrentEffects;    // текущий эффект мы присваиваем тип данных из перечисления

        // конструкто 
        public Potion(string name, int power, string type)
        {
            Name = name;
            Type = type;
            Power = power;
            Status = "Полное";

            ApplyRandomEffect(); // сразу присваиваем эффект для добавленного зелья
            
            // вывод инфы
            Console.WriteLine($"Добавлено новое зелье: {name} - {power} силы");
            Console.WriteLine($"Тип зелья {name} - {type}, Status - {Status}");
        }

        public void IsFireType() // метод для проверки является ли огненным типом
        {
            if (Type == "Fire")
            {
                Console.WriteLine($"{Name} - зелье огенного типа");
            }
        }
        public void HightPowerPotion() // метод для проверки силы
        {
            if (Power > 5)
            {
                Console.WriteLine($"{Name} - Это зелье выше 5 уровня");
            }
            Console.WriteLine($"{Name} - Зелье ниже 5 уровня");
        } 

        public void DrinkPotion() // метод чтобы выпить зелье
        {
            Console.WriteLine($"Зелье {Name} - выпито");
            Status = "Использовано";
            PowerPlayer += Power;
        }

        public void ApplyRandomEffect() // метод для присваивания зельям рандом эффекты
        {
            Random rnd = new Random();

            int effectNumber = rnd.Next(0, 9); // 0-8

            CurrentEffects = (Effect)effectNumber;

            Console.WriteLine($"на зелье '{Name} наложен эффект {CurrentEffects}'");
        }

        public void Drink() // метод для выпивания уже с подробной информацией и switch текущего эффекта
        {
            Console.WriteLine($"Вы выпиваете '{Name}'...");

            int oldHealth = HealthPlayer;
            int oldPower = PowerPlayer;

            switch (CurrentEffects)
            {
                case Effect.Burning:
                    Console.WriteLine("Вы были поддожжены");
                    HealthPlayer -= 5;
                    PowerPlayer -= 5;
                    break;
                case Effect.Freezing:
                    Console.WriteLine("Вы были заморожены на 5 секунд");
                    HealthPlayer -= 5;
                    PowerPlayer -= 5;
                    break;
                case Effect.Poisoning:
                    Console.WriteLine("Вы были отравлены");
                    HealthPlayer -= 15;
                    PowerPlayer -= 5;
                    break;
                case Effect.Healing:
                    Console.WriteLine("Вы были излечены");
                    HealthPlayer += 15;
                    PowerPlayer += 15;
                    break;
                case Effect.ManaRestore:
                    Console.WriteLine("Ваша мана была восстановлена");
                    PowerPlayer += 15;
                    break;
                case Effect.Invisibilaty:
                    Console.WriteLine("Вы получили невидимость");
                    PowerPlayer += 15;
                    break;
                case Effect.SpeedBoost:
                    Console.WriteLine("Ваша скорость увеличена в 2 раза");
                    break;
                case Effect.Strenght:
                    Console.WriteLine("Ваша сила увеличена в 2 раза"); 
                    PowerPlayer += 25;
                    break;
                default:
                    break;
            }
            Console.WriteLine($"\n Статистика:");
            Console.WriteLine($"Здоровье: {oldHealth} => {HealthPlayer} ({HealthPlayer - oldHealth:+0;-0})");
            Console.WriteLine($"Сила: {oldPower} => {PowerPlayer} ({PowerPlayer - oldPower:+0;-0})");
        }
    }
}