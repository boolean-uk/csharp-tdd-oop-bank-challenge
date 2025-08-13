using Boolean.CSharp.Main.Abstract;
using Boolean.CSharp.Main.Enums;
using NUnit.Framework;

namespace Boolean.CSharp.Main.Classes;

public class OverdraftAccount(string accountHolder, string bankBranch) : BankAccount(accountHolder, bankBranch)
{
    private OverdraftRequest? _overdraftRequest = null;
    public override bool CanWithdraw(decimal amount)
    {
        return Balance() + _availableOverdraft - amount >= 0;
    }

    public override void Withdraw(decimal amount, DateTime when)
    {
        if (!CanWithdraw(amount))
        {
            throw new ArgumentException($"Can't withdraw {amount}. There is not enough coverage on account.");
        }

        Transactions.Add(new StandardTransaction(when, amount, TransactionType.Withdrawal));
    }

    public void RequestOverdraft(decimal amount, DateTime when)
    {
        _overdraftRequest = new OverdraftRequest(when, amount);
        _overdraftRequestPending = true;
    }

    public void ApproveOverdraft()
    {
        if (!_overdraftRequestPending)
        {
            throw new InvalidOperationException("No pending overdraft request!");
        }

        if (_overdraftRequest != null) _availableOverdraft = _overdraftRequest.Amount;

        _overdraftRequestPending = false;
    }
}
