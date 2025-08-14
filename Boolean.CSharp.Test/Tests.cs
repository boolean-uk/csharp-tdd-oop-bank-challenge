using Boolean.CSharp.Main;
using Boolean.CSharp.Main.Concrete.Accounts;
using Boolean.CSharp.Main.Concrete.Transactional;
using Boolean.CSharp.Main.Concrete.Transactions;
using Boolean.CSharp.Main.Enums;
using NUnit.Framework;

namespace Boolean.CSharp.Test
{
    [TestFixture]
    public class Tests
    {

        [Test]
        public void CreateCurrentAccount()
        {
            CurrentAccount account = new (new BasicTransactionHandler(), Branch.York);
            Assert.That(account.Type, Is.EqualTo(AccountType.Current));
        }

        [Test]
        public void CreateSavingAccount()
        {
            SavingAccount account = new(new BasicTransactionHandler(), Branch.York);
            Assert.That(account.Type, Is.EqualTo(AccountType.Saving));
        }


        [Test]
        public void TestGetAccountBalance()
        {
            CurrentAccount account = new(new BasicTransactionHandler(), Branch.York);

            account.Deposit(2000m);
            account.WithDraw(1000m);
            decimal balance = account.GetBalance();

            Assert.That(balance, Is.EqualTo(1000m));
        }

        [Test]
        public void TestCreateOverdrawRequest()
        {
            CurrentAccount account = new(new BasicTransactionHandler(), Branch.York);
            account.OverDraft(500m);

            Transaction request = account.GetOverdraftRequests().First();

            Assert.That(request.Type, Is.EqualTo(TransactionType.OverDraft));
            Assert.That(request.Approved, Is.False);
        }

        [Test]
        public void ApproveOverDraft()
        {
            CurrentAccount account = new(new BasicTransactionHandler(), Branch.York);
            account.OverDraft(500m);

            Transaction request = account.GetOverdraftRequests().First();
            request.Approve();

            Assert.That(request.Approved, Is.True);
        }

        [Test]
        public void CantOverWithdraw()
        {
            CurrentAccount account = new(new BasicTransactionHandler(), Branch.York);
            account.WithDraw(500m);

            decimal balance = account.GetBalance();

            Assert.That(balance, Is.EqualTo(0));
        }

        public void CanOverdraft()
        {
            CurrentAccount account = new(new BasicTransactionHandler(), Branch.York);
            Guid id = account.OverDraft(1000);
            account.approveOverDraft(id);

            decimal balance = account.GetBalance();

            Assert.That(balance, Is.EqualTo(0));
        }
    }
}