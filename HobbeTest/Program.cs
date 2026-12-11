using System;
using System.Collections.Generic;
using HobbyLibrary;

namespace HobbyTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Задача 2: Хобби и события ===");
            
            // Создаем не менее трех человек с разными увлечениями
            var p1 = new Person("Алексей", "Кино");
            var p2 = new Person("Мария", "Музыка");
            var p3 = new Person("Дмитрий", "Кино");

            // Список доступных событий для ввода
            Console.WriteLine("Доступные события для ввода:");
            Console.WriteLine("1. Премьера фильма");
            Console.WriteLine("2. Концерт");
            Console.WriteLine("3. Выход нового сериала\n");

            Console.Write("Введите интересующее вас событие: ");
            string userEvent = Console.ReadLine();

            Console.WriteLine("\n--- Реакции людей ---");

            // Проверяем, совпадает ли событие с хобби
            if (userEvent != null && (userEvent.Contains("фильм") || userEvent.Contains("сериал")))
            {
                p1.ReactToEvent(userEvent);
                p3.ReactToEvent(userEvent); // У Дмитрия тоже хобби - Кино
            }
            else if (userEvent != null && userEvent.Contains("Концерт"))
            {
                p2.ReactToEvent(userEvent);
            }
            else
            {
                Console.WriteLine("Никто не заинтересовался этим событием (нет подходящего хобби).");
            }
            
            Console.WriteLine("\nНажми любую клавишу...");
            Console.ReadKey();
        }
    }
}