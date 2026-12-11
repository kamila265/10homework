using System;
using RationalLibrary;

namespace RationalTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Упражнение 12.2: Дроби ===");
            
            Rational r1 = new Rational(1, 2);
            Rational r2 = new Rational(1, 3);

            Console.WriteLine($"r1 = {r1}");
            Console.WriteLine($"r2 = {r2}");
            Console.WriteLine($"r1 + r2 = {r1 + r2}");
            Console.WriteLine($"r1 * r2 = {r1 * r2}");
            Console.WriteLine($"r1 > r2 ? {r1 > r2}");
            
            // Проверка преобразования типов
            Console.WriteLine($"r1 как float: {(float)r1}");
            
            Console.WriteLine("Нажми любую клавишу...");
            Console.ReadKey();
        }
    }
}