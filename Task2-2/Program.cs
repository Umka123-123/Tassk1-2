namespace Task2_2
{
    internal class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        static void Main(string[] args)
        {
            int number = GetInt("number = ");

            int result;
            if (number % 2 == 0)
            {
                result = number * 2;
                Console.WriteLine($"{number} — чётное, умножим на 2");
            }
            else
            {
                result = number + 5;
                Console.WriteLine($"{number} — нечётное, увеличим на 5");
            }

            Console.WriteLine($"result = {result}");
        }

        /// <summary>
        /// Считывает целое число с клавиатуры.
        /// </summary>
        /// <param name="message"> Приглашение для пользователя. </param>
        /// <returns> Введённое число. </returns>
        private static int GetInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int result))
                    return result;
                Console.WriteLine("Ошибка ввода. Введите целое число.");
            }
        }
    }
}
