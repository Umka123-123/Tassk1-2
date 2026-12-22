namespace Task2_1
{
    /// <summary>
    /// Действия над числом.
    /// </summary>
    enum ActionType
    {
        /// <summary>
        /// Оставить без изменения.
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
            // Считываем исходное число с клавиатуры
            double number = GetNumber("number = ");

            // Получаем выбранное пользователем действие
            ActionType action = GetAction();

            // Применяем действие к числу и получаем результат
            double result = ApplyAction(number, action);

            // Выводим результат на экран
            Console.WriteLine($"result = {result}");
        }

        /// <summary>
        /// Применяет выбранное действие к числу.
        /// </summary>
        /// <param name="number"> Исходное число. </param>
        /// <param name="action"> Действие. </param>
        /// <returns> Результат. </returns>
        static double ApplyAction(double number, ActionType action)
        {
            // Если выбрано «увеличить вдвое» — умножаем на 2
            if (action == ActionType.Double)
                return number * 2;

            // Если выбрано «увеличить втрое» — умножаем на 3
            if (action == ActionType.Triple)
                return number * 3;

            // Иначе (None) — возвращаем число без изменений
            return number;
        }

        /// <summary>
        /// Получает действие от пользователя.
        /// </summary>
        /// <returns> Действие. </returns>
        static ActionType GetAction()
        {
            // Выводим меню выбора действия
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("0 - оставить без изменения");
            Console.WriteLine("1 - увеличить вдвое");
            Console.WriteLine("2 - увеличить втрое");

            // Считываем номер действия и преобразуем в enum
            int choice = (int)GetNumber("choice = ");
            return (ActionType)choice;
        }

        /// <summary>
        /// Считывает число с клавиатуры.
        /// </summary>
        /// <param name="message"> Надпись для пользователя. </param>
        /// <returns> Число. </returns>
        static double GetNumber(string message)
        {
            // Выводим подсказку (например, "number = ")
            Console.Write(message);

            // Читаем строку, введённую пользователем
            string input = Console.ReadLine();

            // Преобразуем строку в вещественное число и возвращаем
            return double.Parse(input);
        }
    }
}
