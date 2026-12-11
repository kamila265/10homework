using System;
using LibraryBooks;

namespace LibraryTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ДЗ 12.2: Делегаты и книги ===");
            
            Library lib = new Library();
            // Добавляем книги вразнобой
            lib.AddBook(new Book("Обломов", "Гончаров", "Эксмо"));
            lib.AddBook(new Book("1984", "Оруэлл", "АСТ"));
            lib.AddBook(new Book("Преступление и наказание", "Достоевский", "Азбука"));

            Console.WriteLine("\n--- Исходный список ---");
            lib.PrintAll();

            Console.WriteLine("\n--- Сортировка по Автору ---");
            // Для сравнения авторов
            lib.SortBooks((b1, b2) => string.Compare(b1.Author, b2.Author));
            lib.PrintAll();

            Console.WriteLine("\n--- Сортировка по Названию ---");
            lib.SortBooks((b1, b2) => string.Compare(b1.Title, b2.Title));
            lib.PrintAll();
            
            Console.WriteLine("\nНажми любую клавишу...");
            Console.ReadKey();
        }
    }
}