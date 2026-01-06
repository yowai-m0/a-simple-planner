using System;

namespace main
{
    class Program
    {
        static void Main(string[] args)
        {
            NumberGuesser num1 = new NumberGuesser();
            int num = int.Parse(Console.ReadLine());

            num1.Guess(num);

            num1.GetStatistics();
        }
    }
}