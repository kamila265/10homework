using System;
using BankLibrary;

namespace BankTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Задание 11.1 и 12.1 ===");
            BankFactory factory = new BankFactory();

            var acc1 = factory.CreateAccount();
            var acc2 = factory.CreateAccount("СпецСчет");
            acc1.Balance = 500;
            acc2.Balance = 500;

            Console.WriteLine(acc1.ToString());
            Console.WriteLine(acc2.ToString());
            Console.WriteLine($"Счета равны? {acc1 == acc2}"); 
            factory.CloseAccount("ACC-1");
            Console.WriteLine("Счет ACC-1 удален.");
            
            Console.WriteLine("Нажми любую клавишу...");
            Console.ReadKey();
        }
    }
}