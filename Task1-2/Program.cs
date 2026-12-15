namespace Tassk1_2
{
    internal class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args"> Аргументы. </param>
        static void Main(string[] args)
        {
            double a = GetNumber("a = ");
            double b = GetNumber("b = ");

            double c = Math.Sqrt(a * a + b * b);
            double perimeter = a + b + c;
            double area = a * b / 2.0;

            Console.WriteLine($"c = {c}");
            Console.WriteLine($"P = {perimeter}");
            Console.WriteLine($"S = {area}");
        }

        /// <summary>
        /// Считывает число с клавиатуры.
        /// </summary>
        /// <param name="message"> Надпись для пользователя. </param>
        /// <returns> Число.</returns>
        private static double GetNumber(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            return double.Parse(input);
        }
    }
}

