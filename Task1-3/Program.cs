namespace Tassk1_3
{
    internal class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args"> Аргументы. </param>
        static void Main(string[] args)
        {
            double m = GetNumber("m = ");
            double lambda = GetNumber("λ = ");

            double q = GetHeat(m, lambda);

            Console.WriteLine($"Q = {q}");
        }

        /// <summary>
        /// Вычисляет количество теплоты при плавлении.
        /// </summary>
        /// <param name="m"> Масса. </param>
        /// <param name="lambda"> Удельная теплота плавления. </param>
        /// <returns> Количество теплоты. </returns>
        static double GetHeat(double m, double lambda)
        {
            return lambda * m;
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
