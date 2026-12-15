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

            double Hypotenuse = GetHypotenuse(a, b);
            double perimeter = GetPerimeter(a, b, c);
            double area = GetArea(a, b);

            Console.WriteLine($"c = {c}");
            Console.WriteLine($"P = {perimeter}");
            Console.WriteLine($"S = {area}");
        }

        /// <summary>
        /// Вычисляет гипотенузу прямоугольного треугольника.
        /// </summary>
        /// <param name="a"> Первый катет. </param>
        /// <param name="b"> Второй катет. </param>
        /// <returns> Гипотенуза. </returns>
        static double GetHypotenuse(double a, double b)
        {
            return Math.Sqrt(a * a + b * b);
        }

        /// <summary>
        /// Вычисляет периметр прямоугольного треугольника.
        /// </summary>
        /// <param name="a"> Первый катет. </param>
        /// <param name="b"> Второй катет. </param>
        /// <param name="c"> Гипотенуза. </param>
        /// <returns> Периметр. </returns>
        static double GetPerimeter(double a, double b, double c)
        {
            return a + b + c;
        }

        /// <summary>
        /// Вычисляет площадь прямоугольного треугольника.
        /// </summary>
        /// <param name="a"> Первый катет. </param>
        /// <param name="b"> Второй катет. </param>
        /// <returns> Площадь. </returns>
        static double GetArea(double a, double b)
        {
            return a * b / 2.0;
        }

        /// <summary>
        /// Считывает число с клавиатуры.
        /// </summary>
        /// <param name="message"> Надпись для пользователя. </param>
        /// <returns> Число. </returns>
        static double GetNumber(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            return double.Parse(input);
        }
    }
}
