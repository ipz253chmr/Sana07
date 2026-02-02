using System;
using System.Text;

namespace Sana07
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            try
            {
                Fraction a = new Fraction(1, 2);
                Fraction b = new Fraction(3, 4);
                Fraction c = new Fraction(10, 20);

                Console.WriteLine($"Дріб A: {a}");
                Console.WriteLine($"Дріб B: {b}");
                Console.WriteLine($"Дріб C (10/20): {c}");

                Console.WriteLine("\nАрифметика");
                Console.WriteLine($"A + B = {a + b}");
                Console.WriteLine($"A - B = {a - b}");
                Console.WriteLine($"A * B = {a * b}");
                Console.WriteLine($"A / B = {a / b}");
                Console.WriteLine($"-A = {-a}");

                Console.WriteLine("\nПорівняння");
                Console.WriteLine($"A == C: {a == c}");
                Console.WriteLine($"A != B: {a != b}");
                Console.WriteLine($"A > B: {a > b}");
                Console.WriteLine($"A < B: {a < b}");

                Console.WriteLine("\nІнкремент/Декремент");
                Console.WriteLine($"A до ++: {a}");
                a++;
                Console.WriteLine($"A після ++: {a}");
                a--;
                Console.WriteLine($"A після --: {a}");

                Console.WriteLine("\nПеретворення");
                double doubleVal = b;
                Console.WriteLine($"B як double: {doubleVal}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }
}