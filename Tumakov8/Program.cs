using System;
namespace Tumakov8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Консируктор по умолчанию
            BankAccount account1 = new BankAccount();
            //Конструктор с балансом
            BankAccount account2 = new BankAccount(1000);
            //Конструктор с типом
            BankAccount account3 = new BankAccount(AccountType.Сберегательный);
            //Конструктор с балансом и типом
            BankAccount account4 = new BankAccount(100, AccountType.Текущий);
            account1.PrintInfo();
            account2.PrintInfo();
            account3.PrintInfo();
            account4.PrintInfo();

            account2.Deposit(500);
            account2.Withdraw(400);
            account2.ShowTransactions();
            account2.Dispose();
        }
    }
}
