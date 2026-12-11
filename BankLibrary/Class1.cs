using System;
using System.Collections.Generic;

namespace BankLibrary
{
    public class BankAccount
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }

        internal BankAccount(string number)
        {
            AccountNumber = number;
            Balance = 0;
        }

        public static bool operator ==(BankAccount a, BankAccount b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null)) return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
            return a.AccountNumber == b.AccountNumber && a.Balance == b.Balance;
        }
        public static bool operator !=(BankAccount a, BankAccount b) => !(a == b);
        public override bool Equals(object obj) => obj is BankAccount acc && this == acc;
        public override int GetHashCode() => HashCode.Combine(AccountNumber, Balance);
        public override string ToString() => $"Счет: {AccountNumber}, Баланс: {Balance}";
    }

    public class BankFactory
    {
        private Dictionary<string, BankAccount> accounts = new Dictionary<string, BankAccount>();
        private int counter = 0;

        public BankAccount CreateAccount()
        {
            counter++;
            string newNumber = "ACC-" + counter;
            BankAccount acc = new BankAccount(newNumber);
            accounts.Add(newNumber, acc);
            return acc;
        }

        public BankAccount CreateAccount(string number)
        {
            if (accounts.ContainsKey(number)) return accounts[number];
            BankAccount acc = new BankAccount(number);
            accounts.Add(number, acc);
            return acc;
        }

        public bool CloseAccount(string number)
        {
            return accounts.Remove(number);
        }
    }
}