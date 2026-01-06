using System;

namespace main
{
    class NumberGuesser
    {
        private int HiddenNumber; // поле загаданного числа
        public bool IsGameWon { get; private set; } // свойство, флаг для завершения игры

        private Random rnd = new Random(); // рандомное загаданное число
        public int CountAttempts { get; set; } // свойство колва попыток

        public int MaxAttempts = 10; // поле макс попыток

        public string Result; // поле результат
    
        public NumberGuesser()
        {
            HiddenNumber = rnd.Next(1, 101); // сначала инициализируем рандомным числом 
        }
        public void Guess(int number)
        {
            CountAttempts++; // каждый раз прибавляем попытку

                if (number > HiddenNumber) { Console.WriteLine("Меньше"); }
                else if (number < HiddenNumber) { Console.WriteLine("Больше"); }
                else if (number == HiddenNumber)
                {
                    Console.WriteLine("Угадал");
                    IsGameWon = true; // если угадал, ставим флаг true 
                    Result = "Поздравляем! Вы угадали";
                    return; // выходим 
                }

            Console.WriteLine($"Попытка номер {CountAttempts}");

            if (CountAttempts >= MaxAttempts && !IsGameWon) // если попытки кончились
            {
                Result = "Сочувствуем... Вы не угадали";
            }
        }

        public void GetStatistics() // метод для резултата
        {
            Console.WriteLine($"Количество попыток: {CountAttempts}");
            Console.WriteLine($"Загаданное число: {HiddenNumber}");
            Console.WriteLine($"Результат игры: {Result}");
        }
    }
}
