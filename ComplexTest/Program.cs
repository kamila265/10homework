using System;
using ComplexLibrary;

namespace ComplexTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ДЗ 12.1: Комплексные числа");
            
            ComplexNumber c1 = new ComplexNumber(1, 2);  // 1 + 2i
            ComplexNumber c2 = new ComplexNumber(3, -1); // 3 - 1i

            Console.WriteLine($"c1 = {c1}");
            Console.WriteLine($"c2 = {c2}");
            Console.WriteLine($"c1 + c2 = {c1 + c2}");
            Console.WriteLine($"c1 - c2 = {c1 - c2}");
            Console.WriteLine($"c1 * c2 = {c1 * c2}");
            Console.WriteLine($"c1 == c2 ? {c1 == c2}");
            
            Console.WriteLine("Нажми любую клавишу...");
            Console.ReadKey();
        }
    }
}