using System;

namespace Task2_1
{
    enum ActionType
    {
        None = 0,
        Double = 1,
        Triple = 2
    }

    enum ErrorCode
    {
        None = 0,
        ConvertEnum = 1,
        ConvertToInt = 2,
        ConvertToDouble = 3,
        ActionType = 4
    }

    internal class Program
    {
        private const int NoneChoice = 0;
        private const int DoubleChoice = 1;
        private const int TripleChoice = 2;

        private const double DoubleFactor = 2.0;
        private const double TripleFactor = 3.0;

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

        static double GetResult(double number, double factor)
        {
            return number * factor;
        }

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
