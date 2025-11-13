using System;
namespace Tumakov8.Exercise_8._1_8._3
{
    internal class BankTransaction
    {
        public readonly DateTime Date;
        public readonly decimal Amount;
        public BankTransaction(decimal amount)
        {
            Amount = amount;
            Date = DateTime.Now;
        }
    }
}
