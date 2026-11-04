using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ievadi kateti a");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ievadi kateti b");
            double b = Convert.ToDouble(Console.ReadLine());

            double c = Math.Sqrt(a * a + b * b);
            double S = a * b / 2;
            double P = a + b + c;
            Console.Write("Hipotenūa c =" + c); //pierakstu komentaru
            Console.Write("Laukums S =" + S);
            Console.Write("Laukums P =" + P);
        }
    }
}
