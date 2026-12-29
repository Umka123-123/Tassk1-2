using System;

namespace Task2_1
{
    /// <summary>
    /// Действие, применяемое к числу.
    /// </summary>
    enum ActionType
    {
        /// <summary>
        /// Оставить число без изменения.
        /// </summary>
        None = 0,

        /// <summary>
        /// Увеличить число вдвое.
        /// </summary>
        Double = 1,

        /// <summary>
        /// Увеличить число втрое.
        /// </summary>
        Triple = 2
    }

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
        /// Ошибка преобразования к перечислению.
        /// </summary>
        ConvertEnum = 1,

        /// <summary>
        /// Ошибка преобразования к целому числу.
        /// </summary>
        ConvertToInt = 2,

        /// <summary>
        /// Ошибка преобразования к вещественному числу.
        /// </summary>
        ConvertToDouble = 3,

        /// <summary>
        /// Неправильный выбор действия.
        /// </summary>
        ActionType = 4
    }

    internal class Program
    {
        private const int NoneChoice = 0;
        private const int DoubleChoice = 1;
        private const int TripleChoice = 2;

        private const double DoubleFactor = 2.0;
        private const double TripleFactor = 3.0;

        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            double number = GetNumber("number = ");
            ActionType action = GetAction();

            switch (action)
            {
                case ActionType.None:
                    Console.WriteLine($"result = {number}");
                    break;
                case ActionType.Double:
                    Console.WriteLine($"result = {GetResult(number, DoubleFactor)}");
                    break;
                case ActionType.Triple:
                    Console.WriteLine($"result = {GetResult(number, TripleFactor)}");
                    break;
                default:
                    Console.WriteLine("Неправильный выбор действия");
                    Environment.Exit((int)ErrorCode.ActionType);
                    break;
            }
        }

        /// <summary>
        /// Умножает число на заданный множитель.
        /// </summary>
        /// <param name="number">Исходное число.</param>
        /// <param name="factor">Множитель.</param>
        /// <returns>Результат умножения.</returns>
        static double GetResult(double number, double factor)
        {
            return number * factor;
        }

        /// <summary>
        /// Запрашивает у пользователя выбор действия.
        /// </summary>
        /// <returns>Выбранное действие.</returns>
        static ActionType GetAction()
        {
            Console.WriteLine("Выберите действие:");
            Console.WriteLine($"{NoneChoice} - оставить без изменения");
            Console.WriteLine($"{DoubleChoice} - увеличить вдвое");
            Console.WriteLine($"{TripleChoice} - увеличить втрое");

            int choice = (int)GetNumber("choice = ");

            if (!Enum.IsDefined(typeof(ActionType), choice))
            {
                Console.WriteLine("Неправильный выбор действия");
                Environment.Exit((int)ErrorCode.ConvertEnum);
                return ActionType.None;
            }

            return (ActionType)choice;
        }

        /// <summary>
        /// Считывает вещественное число с клавиатуры.
        /// </summary>
        /// <param name="message">Приглашение для ввода.</param>
        /// <returns>Введённое число.</returns>
        static double GetNumber(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input) || !double.TryParse(input, out double result))
            {
                Console.WriteLine("Введено не число");
                Environment.Exit((int)ErrorCode.ConvertToDouble);
                return 0;
            }

            return result;
        }
    }
}
