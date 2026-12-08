namespace Task2_1
{
    /// <summary>
    /// Действия над числом.
    /// </summary>
    enum ActionType
    {
        None = 1,
        Double = 2,
        Triple = 3
    }

    internal class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        static void Main(string[] args)
        {
            double number = GetDouble("number = ");
            ActionType action = GetActionType();

            double result;
            if (action == ActionType.None)
            {
                result = number;
            }
            else if (action == ActionType.Double)
            {
                result = number * 2;
            }
            else if (action == ActionType.Triple)
            {
                result = number * 3;
            }
            else
            {
                result = number;
            }

            Console.WriteLine($"result = {result}");
        }

        /// <summary>
        /// Считывает вещественное число с клавиатуры.
        /// </summary>
        /// <param name="message"> Приглашение для пользователя. </param>
        /// <returns> Введённое число. </returns>
        private static double GetDouble(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();
                if (double.TryParse(input, out double result))
                    return result;
                Console.WriteLine("Ошибка ввода. Введите число.");
            }
        }

        /// <summary>
        /// Считывает выбор действия с клавиатуры.
        /// </summary>
        /// <returns> Выбранное действие. </returns>
        private static ActionType GetActionType()
        {
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1 - оставить без изменения");
            Console.WriteLine("2 - увеличить вдвое");
            Console.WriteLine("3 - увеличить втрое");

            while (true)
            {
                Console.Write("choice = ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int choice) &&
                    Enum.IsDefined(typeof(ActionType), choice))
                {
                    return (ActionType)choice;
                }
                Console.WriteLine("Ошибка ввода. Введите 1, 2 или 3.");
            }
        }
    }
}
