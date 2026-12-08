namespace Task2_3_15
{
    internal class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        static void Main(string[] args)
        {
            double a = GetDouble("a = ");
            double b = GetDouble("b = ");
            double c = GetDouble("c = ");
            double d = GetDouble("d = ");

            if (a > b)
                (a, b) = (b, a);
            if (c > d)
                (c, d) = (d, c);

            Console.WriteLine($"Отрезок 1: [{a}; {b}]");
            Console.WriteLine($"Отрезок 2: [{c}; {d}]");

            // Полное совпадение
            if (a == c && b == d)
            {
                Console.WriteLine("Отрезки полностью совпадают.");
                return;
            }

            // Не пересекаются (строго левее или правее)
            if (b < c || d < a)
            {
                Console.WriteLine("Отрезки не пересекаются.");
                return;
            }

            // Один вложен в другой (строго внутри)
            if ((a < c && d < b) || (c < a && b < d))
            {
                Console.WriteLine("Один отрезок полностью вложен в другой.");
                return;
            }

            // Касание в одной точке
            if (b == c || d == a)
            {
                double point = (b == c) ? b : a;
                Console.WriteLine($"Отрезки касаются в точке x = {point}.");
                return;
            }

            // Пересечение с общим отрезком
            double left = Math.Max(a, c);
            double right = Math.Min(b, d);
            Console.WriteLine($"Отрезки пересекаются, общий отрезок: [{left}; {right}].");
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
    }
}
