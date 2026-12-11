using System;
using EventLibrary;

namespace EventTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Задача 1: Мероприятия ===");
            
            EventManager manager = new EventManager();
            
            // Создаем студентов 
            manager.AddStudent(new Student("Иванов", "Группа А") { MissedEventsCount = 5 });
            manager.AddStudent(new Student("Петров", "Группа А") { MissedEventsCount = 1 });
            manager.AddStudent(new Student("Сидоров", "Группа А") { MissedEventsCount = 0 });
            
            manager.AddStudent(new Student("Смирнова", "Группа Б") { MissedEventsCount = 3 });
            manager.AddStudent(new Student("Кузнецов", "Группа Б") { MissedEventsCount = 0 });

            // Подписываемся на событие 
            manager.EventCreated += (eventName, selected) =>
            {
                Console.WriteLine($"\nСоздано мероприятие: {eventName}");
                Console.WriteLine("Выбраны студенты:");
                foreach (var s in selected)
                {
                    Console.WriteLine($"- {s.Name} ({s.Group})");
                }
            };

            // Проводим розыгрыш 
            manager.CreateEvent("Театральная постановка", 1);
            
            Console.WriteLine("\nНажми любую клавишу...");
            Console.ReadKey();
        }
    }
}