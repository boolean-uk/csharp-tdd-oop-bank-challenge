using Boolean.CSharp.Main.Abstract;
using Boolean.CSharp.Main.Enums;

namespace Boolean.CSharp.Main.Classes;

public class SavingsAccount(string accountHolder, string bankBranch) : BankAccount(accountHolder, bankBranch)
{
    public override bool CanWithdraw(decimal amount)
    {
        return Balance() - amount >= 0;
    }

    public override void Withdraw(decimal amount, DateTime when)
    {
        if (!CanWithdraw(amount))
        {
            throw new ArgumentException($"Can't withdraw {amount}. There is not enough coverage on account.");
        }

        Transactions.Add(new StandardTransaction(when, amount, TransactionType.Withdrawal));
    }
}
