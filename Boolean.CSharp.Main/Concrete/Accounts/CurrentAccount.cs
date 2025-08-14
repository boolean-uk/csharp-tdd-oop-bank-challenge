using Boolean.CSharp.Main.Abstract;
using Boolean.CSharp.Main.Concrete.Transactional;
using Boolean.CSharp.Main.Enums;
using Boolean.CSharp.Main.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boolean.CSharp.Main.Concrete.Accounts
{
    public class CurrentAccount : Account, ITransactionable
    {
        private ITransactionHandler _transactionHandler;

        public CurrentAccount(ITransactionHandler handler, Branch branch) : base(branch)
        {
            _transactionHandler = handler;
        }

        public List<Transaction> GetOverdraftRequests()
        {
            return this._transactions;
        }

        public void Deposit(decimal amount)
        {
            _transactionHandler.Deposit(amount, this._transactions);
        }

        public decimal GetBalance()
        {
            return _transactionHandler.CalculateBalance(_transactions);
        }

        public Guid OverDraft(decimal amount)
        {
            return _transactionHandler.RequestOverdraft(amount, this._transactions);
        }

        public void SetTransactionHandler(ITransactionHandler handler)
        {
            _transactionHandler = handler;
        }

        public void WithDraw(decimal amount)
        {
            _transactionHandler.WithDraw(amount, this._transactions);
        }

        public void WriteStatement()
        {
            Console.WriteLine($"{this.Type} account | {this.Branch} Branch\n-------------------------------------------------------------------------");
            Console.WriteLine("{0,10} || {1,10} || {2,10} || {3,10} || {4, 10}", "Date", "Credit", "Debit", "Overdraft", "Balance");
            foreach (Transaction transaction in _transactions.OrderByDescending(t => t.Created).Where(t => t.Approved == true))
            {

                Console.WriteLine("{0,10} || {1,10} || {2,10} || {3,10} || {4,10}",
                        transaction.Created.ToShortDateString(),
                        transaction.Type == TransactionType.Credit ? transaction.Amount : 0,
                        transaction.Type == TransactionType.Debit ? transaction.Amount : 0,
                        transaction.Type == TransactionType.OverDraft ? transaction.Amount : 0,
                        transaction.NewBalance, "\n\n\n");
            }
            ;
        }

        public void approveOverDraft(Guid id)
        {
            _transactionHandler.ApproveOverdraft(_transactions, id);
        }

    }
}
