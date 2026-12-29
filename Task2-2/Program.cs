using System;

namespace Task2_2
{
    internal class Program
    {
        private const int EvenDivisor = 2;
        private const int EvenFactor = 2;
        private const int OddAddend = 5;

        static void Main(string[] args)
        {
            int number = GetInt("number = ");

            int result;
            if (number % EvenDivisor == 0)
            {
                result = number * EvenFactor;
                Console.WriteLine($"{number} — чётное, умножим на {EvenFactor}");
            }
            else
            {
                result = number + OddAddend;
                Console.WriteLine($"{number} — нечётное, увеличим на {OddAddend}");
            }

            Console.WriteLine($"result = {result}");
        }

        private static int GetInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int result))
                {
                    return result;
                }

                Console.WriteLine("Ошибка ввода. Введите целое число.");
            }
        }
    }
}
