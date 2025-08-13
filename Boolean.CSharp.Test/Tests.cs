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
            CurrentAccount account = new (new BasicTransactionHandler());
            Assert.That(account.Type, Is.EqualTo(AccountType.Current));
        }

        [Test]
        public void CreateSavingAccount()
        {
            SavingAccount account = new(new BasicTransactionHandler());
            Assert.That(account.Type, Is.EqualTo(AccountType.Saving));
        }

        [Test]
        public void TestGenerateBankStatement()
        {
            CurrentAccount account = new(new BasicTransactionHandler());

            account.Deposit(2000m);
            account.WithDraw(1000m);
            account.WithDraw(500m);

            Assert.That(account.Type, Is.EqualTo(AccountType.Saving));
        }

        [Test]
        public void TestGetAccountBalance()
        {
            CurrentAccount account = new(new BasicTransactionHandler());

            account.Deposit(2000m);
            account.WithDraw(1000m);
            decimal balance = account.GetBalance();

            Assert.That(balance, Is.EqualTo(1000m));
        }

        [Test]
        public void TestCreateOverdrawRequest()
        {
            CurrentAccount account = new(new BasicTransactionHandler());
            account.OverDraft(500m);

            OverdraftRequest request = account.GetOverdraftRequests().First();

            Assert.That(request is OverdraftRequest, Is.True);
            Assert.That(request.Approved, Is.False);
        }

        public void ApproveOverDraft()
        {
            CurrentAccount account = new(new BasicTransactionHandler());
            account.OverDraft(500m);

            OverdraftRequest request = account.GetOverdraftRequests().First();
            request.Approve();

            Assert.That(request.Approved, Is.True);
        }
    }
}