using System;
using System.Collections;
using System.IO;
using Tumakov8.Exercise_8._1_8._3;
namespace Tumakov8
{
    internal class BankAccount
    {
        private static int _lastNumber = 1;// Общая переменная для всех счетов
        private int _accountNumber;// Номер счёта
        private decimal _balance;// Баланс
        private AccountType _type;// Тип счёта
        private Queue _transactions;// Очередь для хранения операций

        // Свойства
        public int AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public AccountType Type { get; set; }

        //Конструкторы
        public BankAccount()// Конструктор по умолчанию
        {
            _accountNumber = GenerateAccountNumber();
            _balance = 0;
            _type = AccountType.Текущий;
            _transactions = new Queue();

        }
        public BankAccount(decimal balance)// Конструктор только с балансом
        {
            _accountNumber = GenerateAccountNumber();
            _balance = balance;
            _type = AccountType.Текущий;
            _transactions = new Queue();
        }
        public BankAccount(AccountType type)// Конструктор только с типом
        {
            _accountNumber = GenerateAccountNumber();
            _balance = 0;
            _type = type;
            _transactions = new Queue();
        }
        public BankAccount(decimal balance, AccountType type)// Конструктор с балансом и типом
        {
            _accountNumber = GenerateAccountNumber();
            _balance = balance;
            _type = type;
            _transactions = new Queue();
        }
        // Метод генерации нового номера счёта
        private static int GenerateAccountNumber()
        {
            _lastNumber++;
            return _lastNumber;
        }
        // Метод пополнения счёта
        public void Deposit(decimal amount)
        {
            _balance += amount;
            Console.WriteLine($"На счёт {_accountNumber} зачислено {amount} руб.");
            //При изменении баланса счета создается новый объект класса
            BankTransaction transaction = new BankTransaction(amount);
            _transactions.Enqueue(transaction);
        }
        // Метод снятия денег со счёта
        public void Withdraw(decimal amount)
        {
            if (amount <= _balance)
            {
                _balance -= amount;
                Console.WriteLine($"Со счёта {_accountNumber} снято {amount} руб.");
            }
            else
            {
                Console.WriteLine("Недостаточно средств!");
            }
            BankTransaction transaction = new BankTransaction(amount);
            _transactions.Enqueue(transaction);
        }
        // Метод для вывода информации о счёте
        public void PrintInfo()
        {
            Console.WriteLine($"Номер счёта: {_accountNumber}, Тип: {_type}, Баланс: {_balance} руб.");
        }
        // Метод для просмотра истории операций
        public void ShowTransactions()
        {
            foreach(BankTransaction t in _transactions)
            {
                Console.WriteLine($"{t.Date} - сумма {t.Amount}");
            }
        }
        // Метод для записи истории в файл
        public void Dispose()
        {
            string fileName = @"..\..\TextFile1.txt";

            using (StreamWriter file = new StreamWriter(fileName))//Если использовать конструкцию using, то StreamWriter закроется автоматически при выходе из блока.
            {
                file.WriteLine($"История операций для счёта {_accountNumber}:");

                foreach (BankTransaction t in _transactions)
                {
                    file.WriteLine($"{t.Date} - сумма {t.Amount}");
                }
            }
            Console.WriteLine($"История операций сохранена в файл {fileName}");
            GC.SuppressFinalize(this);
        }
    }
}