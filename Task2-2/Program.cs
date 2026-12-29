using System;

namespace Task2_2
{
    /// <summary>
    /// Коды ошибок программы.
    /// </summary>
    enum ErrorCode
    {
        /// <summary>
        /// Ошибка отсутствует.
        /// </summary>
        None = 0,

        /// <summary>
        /// Ошибка преобразования к целому числу.
        /// </summary>
        ConvertToInt = 2
    }

    internal class Program
    {
        private const int EvenDivisor = 2;
        private const int EvenFactor = 2;
        private const int OddAddend = 5;

        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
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

        /// <summary>
        /// Считывает целое число с клавиатуры.
        /// </summary>
        /// <param name="message">Приглашение для ввода.</param>
        /// <returns>Введённое целое число.</returns>
        private static int GetInt(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input) || !int.TryParse(input, out int result))
            {
                Console.WriteLine("Введено не целое число");
                Environment.Exit((int)ErrorCode.ConvertToInt);
                return 0;
            }

            return result;
        }
    }
}
