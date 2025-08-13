using Boolean.CSharp.Test;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Boolean.CSharp.Main

{
    public abstract class Account
    {
        private List<Transaction> _transactions { get; set; } = new List<Transaction>();
        public List<Transaction> GetTransactionHistory() => _transactions;

        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid AccountNumber { get; private set; } = Guid.NewGuid();
        public string CustomerName { get; private set; }

        public decimal Balance => _transactions.Sum(t => t.Type == TransactionType.Credit ? t.Amount : -t.Amount);

        public BranchType? Branch { get; private set; }
        public void AssignBranch(BranchType branch) => Branch = branch;

        // Overdraft
        private OverdraftRequest? _currentOverdraft;
        private decimal _approvedOverdraftLimit = 0m;

        protected Account(string customerName)
        {
            CustomerName = customerName;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            var newBalance = Balance + amount;
            _transactions.Add(new Transaction(amount, TransactionType.Credit, newBalance));
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            var newBalance = Balance - amount;

            if (newBalance < -_approvedOverdraftLimit)
                throw new InvalidOperationException("Withdrawal would exceed overdraft limit.");

            _transactions.Add(new Transaction(amount, TransactionType.Debit, newBalance));
        }

        public OverdraftRequest RequestOverdraft(decimal limit)
        {
            if (limit < 0) throw new ArgumentOutOfRangeException(nameof(limit));
            _currentOverdraft = new OverdraftRequest(limit);
            return _currentOverdraft;
        }

        public void ApproveOverdraft(OverdraftRequest request)
        {
            if (_currentOverdraft != request) throw new InvalidOperationException("Unknown overdraft request.");
            request.Status = OverdraftStatus.Approved;
            _approvedOverdraftLimit = request.Limit;
        }

        public void RejectOverdraft(OverdraftRequest request)
        {
            if (_currentOverdraft != request) throw new InvalidOperationException("Unknown overdraft request.");
            request.Status = OverdraftStatus.Rejected;
            _approvedOverdraftLimit = 0m;
        }
    }
}

