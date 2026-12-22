namespace Task2_1
{
    /// <summary>
    /// Перечислимый тип для выбора действия.
    /// </summary>
    enum ActionType
    {
        /// <summary>
        /// Значение по умолчанию.
        /// </summary>
        None = 0,

        /// <summary>
        /// Увеличить вдвое.
        /// </summary>
        Double,

        /// <summary>
        /// Увеличить втрое.
        /// </summary>
        Triple
    }

    /// <summary>
    /// Коды ошибок.
    /// </summary>
    enum ErrorCode
    {
        /// <summary>
        /// Значение по умолчанию.
        /// </summary>
        None = 0,

        /// <summary>
        /// Неправильное преобразование к типу Enum.
        /// </summary>
        ConvertEnum = 1,

        /// <summary>
        /// Неправильное преобразование к целому числу.
        /// </summary>
        ConvertToInt = 2,

        /// <summary>
        /// Неправильное преобразование к вещественному числу.
        /// </summary>
        ConvertToDouble = 3,

        /// <summary>
        /// Неправильный выбор действия.
        /// </summary>
        ActionType = 4
    }

    /// <summary>
    /// Точка входа.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Множитель для действия «увеличить вдвое».
        /// </summary>
        private const double DoubleFactor = 2.0;

        /// <summary>
        /// Множитель для действия «увеличить втрое».
        /// </summary>
        private const double TripleFactor = 3.0;

        /// <summary>
        /// Основная функция.
        /// </summary>
        /// <param name="args"> Список аргументов.</param>
        static void Main(string[] args)
        {
            double number = GetDouble("number = ");
            ActionType actionType = GetActionType();

            switch (actionType)
            {
                case ActionType.None:
                    {
                        Console.WriteLine($"result = {number}");
                        break;
                    }
                case ActionType.Double:
                    {
                        double result = GetDoubleResult(number, DoubleFactor);
                        Console.WriteLine($"result = {result}");
                        break;
                    }
                case ActionType.Triple:
                    {
                        double result = GetTripleResult(number, TripleFactor);
                        Console.WriteLine($"result = {result}");
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Неправильный выбор действия");
                        Environment.Exit((int)ErrorCode.ActionType);
                        break;
                    }
            }
        }

        /// <summary>
        /// Увеличивает число вдвое.
        /// </summary>
        /// <param name="number"> Исходное число. </param>
        /// <param name="factor"> Множитель. </param>
        /// <returns> Результат умножения.</returns>
        private static double GetDoubleResult(double number, double factor)
        {
            return number * factor;
        }

        /// <summary>
        /// Увеличивает число втрое.
        /// </summary>
        /// <param name="number"> Исходное число. </param>
        /// <param name="factor"> Множитель. </param>
        /// <returns> Результат умножения на три.</returns>
        private static double GetTripleResult(double number, double factor)
        {
            return number * factor;
        }

        /// <summary>
        /// Получает действие от пользователя.
        /// </summary>
        /// <returns> Действие. </returns>
        private static ActionType GetActionType()
        {
            Console.WriteLine("Выберите действие: None, Double или Triple");
            string? input = Console.ReadLine();
            if (!Enum.TryParse(input, ignoreCase: true, out ActionType result))
            {
                Console.WriteLine("Неправильный выбор");
                Environment.Exit((int)ErrorCode.ConvertEnum);
            }

            return result;
        }

        /// <summary>
        /// Получает целое число из консоли.
        /// </summary>
        /// <param name="message"> Сообщение пользователю. </param>
        /// <returns> Целое число. </returns>
        /// <remarks> Аварийно завершает программу с кодом ошибки. </remarks>
        private static int GetInt(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int result))
            {
                Console.WriteLine("Введено не целое число");
                Environment.Exit((int)ErrorCode.ConvertToInt);
            }

            return result;
        }

        /// <summary>
        /// Получает вещественное число.
        /// </summary>
        /// <param name="message"> Сообщение пользователю. </param>
        /// <returns> Вещественное число.</returns>
        /// <remarks> Аварийно завершает программу с кодом ошибки. </remarks>
        private static double GetDouble(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine();
            if (!double.TryParse(input, out double result))
            {
                Console.WriteLine("Введено не вещественное число");
                Environment.Exit((int)ErrorCode.ConvertToDouble);
            }

            return result;
        }
    }
}
