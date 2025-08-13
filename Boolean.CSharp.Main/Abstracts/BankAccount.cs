using System.Text;
using Boolean.CSharp.Main.Abstracts;
using Boolean.CSharp.Main.Classes;
using Boolean.CSharp.Main.Enums;

namespace Boolean.CSharp.Main.Abstract;

public abstract class BankAccount
{
    public Guid AccountNumber { get; }
    public string AccountHolder { get; }
    public string BankBranch { get; }
    public DateTime DateOpened { get; }
    public List<Transaction> Transactions { get; }

    protected decimal _availableOverdraft = 0;
    protected bool _overdraftRequestPending = false;

    public BankAccount(string accountHolder, string bankBranch)
    {
        if (string.IsNullOrEmpty(accountHolder))
        {
            throw new ArgumentException("Name on account can't be empty.");
        }

        if (string.IsNullOrEmpty(bankBranch))
        {
            throw new ArgumentException("Account needs to be managed by a branch!");
        }

        AccountNumber = Guid.NewGuid();
        AccountHolder = accountHolder;
        BankBranch = bankBranch;
        DateOpened = DateTime.Now;
        Transactions = [];
    }

    public abstract bool CanWithdraw(decimal amount);
    public abstract void Withdraw(decimal amount, DateTime datetime);

    public decimal Balance()
    {
        //deposits - withdrawals
        return Transactions.Where(t => t.Type == TransactionType.Deposit).Sum(t => t.Amount) - Transactions.Where(t => t.Type == TransactionType.Withdrawal).Sum(t => t.Amount);
    }

    public void Deposit(decimal amount, DateTime when)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Transaction amount cannot be less than zero.");
        }

        Transactions.Add(new StandardTransaction(when, amount, TransactionType.Deposit));
    }

    public string GenerateStatement()
    {
        decimal balance = this.Balance();

        var orderedTransactions = Transactions.OrderByDescending(t => t.Date);
        var statement = new StringBuilder("date       || credit  || debit  || balance\n");
        foreach (var transaction in orderedTransactions)
        {
            var deposit = transaction.Type == TransactionType.Deposit ? transaction.Amount.ToString("F2") : "";
            var withdrawal = transaction.Type == TransactionType.Withdrawal ? transaction.Amount.ToString("F2") : "";

            statement.AppendLine($"{transaction.Date:dd/MM/yyyy} || {deposit,-7} || {withdrawal,-6} || {balance:F2}");

            balance += transaction.Type == TransactionType.Withdrawal ? transaction.Amount : -transaction.Amount;
        }

        return statement.ToString();
    }
}
