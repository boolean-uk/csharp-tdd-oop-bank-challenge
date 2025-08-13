using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boolean.CSharp.Main
{
    public class Transaction
    {
        public DateTime Date { get; } = DateTime.Now;
        public decimal Amount { get; }
        public TransactionType Type { get; }
        public decimal Balance { get; }

        public Transaction(decimal amount, TransactionType type, decimal balance)
        {
            Amount = amount;
            Type = type;
            Balance = balance;
        }
    }
}
