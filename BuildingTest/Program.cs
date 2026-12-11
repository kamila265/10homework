using System;
using BuildingLibrary;

namespace BuildingTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ДЗ 11.1: Здания ===");
            
            // Создаем здания
            var b1 = Creator.CreateBuild("Школа");
            var b2 = Creator.CreateBuild("Больница", 99);
            
            Console.WriteLine($"Создано: {b1.Name}, ID: {b1.Id}");
            Console.WriteLine($"Создано: {b2.Name}, ID: {b2.Id}");

            // Удаляем школу по её ID
            Creator.RemoveBuild(b1.Id);
            Console.WriteLine($"Здание '{b1.Name}' удалено.");
            
            Console.WriteLine("Нажми любую клавишу...");
            Console.ReadKey();
        }
    }
}