namespace Task2_1
{
    /// <summary>
    /// Действия над числом.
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
    /// Точка входа в программу.
    /// </summary>
    internal class Program
    {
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
                case (ActionType.None):
                    {
                        Console.WriteLine($"result = {number}");
                        break;
                    }
                case (ActionType.Double):
                    {
                        double result = GetDoubleResult(number, 2);
                        Console.WriteLine($"result = {result}");
                        break;
                    }
                case (ActionType.Triple):
                    {
                        double result = GetTripleResult(number);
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
        private static double GetDoubleResult(double number, int factor)
        {
            return number * factor;
        }

        /// <summary>
        /// Увеличивает число втрое.
        /// </summary>
        /// <param name="number"> Исходное число. </param>
        /// <returns> Результат умножения на три.</returns>
        private static double GetTripleResult(double number)
        {
            return number * 3;
        }

        /// <summary>
        /// Получает действие от пользователя.
        /// </summary>
        /// <returns> Действие. </returns>
        /// <remarks> Аварийно завершает программу с кодом ошибки. </remarks>
        private static ActionType GetActionType()
        {
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("0 - оставить без изменения");
            Console.WriteLine("1 - увеличить вдвое");
            Console.WriteLine("2 - увеличить втрое");

            int choice = GetInt("choice = ");
            if (!Enum.IsDefined(typeof(ActionType), choice))
            {
                Console.WriteLine("Неправильный выбор");
                Environment.Exit((int)ErrorCode.ConvertEnum);
            }

            return (ActionType)choice;
        }

        /// <summary>
        /// Получает целое число из консоли.
        /// </summary>
        /// <param name="message"> Сообщение пользователю.</param>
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
        /// <remarks> Аварийно завершает программу с кодом ошибки.</remarks>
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
