namespace Tassk1_3
{
    /// <summary>
    /// Режимы работы программы.
    /// </summary>
    enum ModeType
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
        /// Неправильное преобразование к целому числу.
        /// </summary>
        ConvertToInt = 2,

        /// <summary>
        /// Неправильное преобразование к вещественному числу.
        /// </summary>
        ConvertToDouble = 3,

        /// <summary>
        /// Неправильный выбор режима.
        /// </summary>
        ModeType = 4
    }

    /// <summary>
    /// Точка входа в программу.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Основная функция.
        /// </summary>
        /// <param name="args"> Список аргументов. </param>
        static void Main(string[] args)
        {
            ModeType modeType = GetModeType();

            switch (modeType)
            {
                case ModeType.None:
                    {
                        Console.WriteLine("Режим не выбран");
                        break;
                    }
                case ModeType.Heat:
                    {
                        double m = GetDouble("m = ");
                        double lambda = GetDouble("λ = ");

                        double q = GetHeat(m, lambda);

                        Console.WriteLine($"Q = {q}");
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Неправильный выбор режима");
                        Environment.Exit((int)ErrorCode.ModeType);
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
        /// Получает режим работы от пользователя.
        /// </summary>
        /// <returns> Режим. </returns>
        /// <remarks> Аварийно завершает программу с кодом ошибки. </remarks>
        private static ModeType GetModeType()
        {
            Console.WriteLine("Выберите режим:");
            Console.WriteLine("0 - ничего не делать");
            Console.WriteLine("1 - вычислить количество теплоты Q = λ · m");

            int choice = GetInt("choice = ");
            if (!Enum.IsDefined(typeof(ModeType), choice))
            {
                Console.WriteLine("Неправильный выбор");
                Environment.Exit((int)ErrorCode.ConvertEnum);
            }

            return (ModeType)choice;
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
