using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Boolean.CSharp.Main.Concrete.Transactional;
using Boolean.CSharp.Main.Interfaces;

namespace Boolean.CSharp.Main.Concrete.Transactions
{
    public class BasicTransactionHandler : ITransactionHandler
    {
        public void ApproveOverdraft(List<Transaction> t, Guid id)
        {
           Transaction? d = t.Find(t => t.Id == id);
           decimal balance = CalculateBalance(t);
           if(balance + d?.Amount <= 0 && t.Last().Id == id)  
            { 
                d?.Approve(); 
            }
        }

        public decimal CalculateBalance(List<Transaction> t)
        {
            return t.FindAll(t => t.Approved == true).ToList().Sum(r => r.Amount);
        }

        public void Deposit(decimal amount, List<Transaction> t)
        {
            amount = Math.Max(amount, 0);
            decimal newBalance = CalculateBalance(t) + amount;
            Transaction transaction = new(amount, Enums.TransactionType.Credit, newBalance);
            transaction.Approve();
            t.Add(transaction);
        }

        public Guid RequestOverdraft(decimal amount, List<Transaction> r)
        {
            decimal newBalance = CalculateBalance(r) - amount;
            Transaction request = new(0 - amount, Enums.TransactionType.OverDraft, newBalance);
            r.Add(request);
            return request.Id;
        }

        public void WithDraw(decimal amount, List<Transaction> t)
        {
            amount = 0m - Math.Abs(amount);
            decimal newBalance = CalculateBalance(t) + amount;
            Transaction transaction = new(amount, Enums.TransactionType.Debit, newBalance);
            decimal balance = CalculateBalance(t);
            if(balance >= Math.Abs(amount))
            {
                transaction.Approve();
            }
            t.Add(transaction);
        }
    }
}
