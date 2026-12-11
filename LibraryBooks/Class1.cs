using System;
using System.Collections.Generic;

namespace LibraryBooks
{
    // Класс Книга
    public class Book
    {
        public string Title { get; set; }     // Название
        public string Author { get; set; }    // Автор
        public string Publisher { get; set; } // Издательство

        public Book(string title, string author, string publisher)
        {
            Title = title;
            Author = author;
            Publisher = publisher;
        }

        public override string ToString() => $"'{Title}' | Автор: {Author} | Изд-во: {Publisher}";
    }

    // Делегат для сортировки
    public delegate int BookComparison(Book x, Book y);

    // Класс-контейнер (Библиотека книг)
    public class Library
    {
        private List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            books.Add(book);
        }

        // Метод сортировки, который принимает делегат
        public void SortBooks(BookComparison comparison)
        {
            books.Sort(new Comparison<Book>(comparison));
        }

        public void PrintAll()
        {
            foreach (var b in books)
            {
                Console.WriteLine(b);
            }
        }
    }
}