using System;
namespace Tumakov11
{
    internal class BankTransaction
    {
        public DateTime Date { get; }
        public decimal Amount { get; }

        public BankTransaction(decimal amount)
        {
            Amount = amount;
            Date = DateTime.Now;
        }
    }
}
