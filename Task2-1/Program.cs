namespace Tassk1_3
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
        /// Вычислить количество теплоты.
        /// </summary>
        Heat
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
        /// Недопустимая масса.
        /// </summary>
        DomainMass = 2,

        /// <summary>
        /// Неправильное преобразование к целому числу.
        /// </summary>
        ConvertToInt = 3,

        /// <summary>
        /// Недопустимая удельная теплота плавления.
        /// </summary>
        DomainLambda = 4,

        /// <summary>
        /// Неправильное преобразование к вещественному числу.
        /// </summary>
        ConvertToDouble = 5,

        /// <summary>
        /// Неправильный выбор действия.
        /// </summary>
        ActionType = 6
    }

    /// <summary>
    /// Точка входа.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Основная функция.
        /// </summary>
        /// <param name="args"> Список аргументов.</param>
        static void Main(string[] args)
        {
            double m = GetMass("Введите массу m = ");
            double lambda = GetLambda("Введите удельную теплоту плавления λ = ");
            ActionType actionType = GetActionType();

            switch (actionType)
            {
                case ActionType.Heat:
                    {
                        double q = GetHeat(m, lambda);
                        Console.WriteLine($"Количество теплоты Q = {q}");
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
        /// Вычисляет количество теплоты при плавлении.
        /// </summary>
        /// <param name="m"> Масса. </param>
        /// <param name="lambda"> Удельная теплота плавления. </param>
        /// <returns> Количество теплоты. </returns>
        private static double GetHeat(double m, double lambda)
        {
            return lambda * m;
        }

        /// <summary>
        /// Получает действие от пользователя.
        /// </summary>
        /// <returns> Действие. </returns>
        private static ActionType GetActionType()
        {
            Console.WriteLine("Выберите действие: Heat");
            string? input = Console.ReadLine();
            if (!Enum.TryParse(input, ignoreCase: true, out ActionType result))
            {
                Console.WriteLine("Неправильный выбор");
                Environment.Exit((int)ErrorCode.ConvertEnum);
            }

            return result;
        }

        /// <summary>
        /// Получает массу.
        /// </summary>
        /// <param name="message"> Сообщение пользователю. </param>
        /// <returns> Масса. </returns>
        /// <remarks> Аварийно завершает программу с кодом ошибки. </remarks>
        private static double GetMass(string message)
        {
            double m = GetDouble(message);
            if (m <= 0)
            {
                Console.WriteLine("Масса должна быть больше нуля");
                Environment.Exit((int)ErrorCode.DomainMass);
            }

            return m;
        }

        /// <summary>
        /// Получает удельную теплоту плавления.
        /// </summary>
        /// <param name="message"> Сообщение пользователю. </param>
        /// <returns> Удельная теплота плавления. </returns>
        /// <remarks> Аварийно завершает программу с кодом ошибки. </remarks>
        private static double GetLambda(string message)
        {
            double lambda = GetDouble(message);
            if (lambda <= 0)
            {
                Console.WriteLine("Удельная теплота плавления должна быть больше нуля");
                Environment.Exit((int)ErrorCode.DomainLambda);
            }

            return lambda;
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
        /// <returns> Вещественное число. </returns>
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
