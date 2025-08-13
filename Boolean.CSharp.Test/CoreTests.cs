using Boolean.CSharp.Main.Classes;
using NUnit.Framework;

namespace Boolean.CSharp.Test
{
    [TestFixture]
    public class CoreTests
    {
        [Test]
        public void Deposit_Increases_Balance()
        {
            SavingsAccount account = new("Reduan Azouaghe", "Oslo");
            account.Deposit(1000m, new DateTime(2024, 01, 10));

            Assert.AreEqual(1000m, account.Balance());
        }

        [Test]
        public void Withdraw_Decreases_Balance()
        {
            SavingsAccount account = new("Reduan Azouaghe", "Oslo");
            account.Deposit(1000m, new DateTime(2024, 01, 10));
            account.Withdraw(1m, new DateTime(2024, 01, 11));

            Assert.AreEqual(999m, account.Balance());
        }

        [Test]
        public void Withdraw_Throws_When_Insufficient_Funds()
        {
            SavingsAccount account = new("Reduan Azouaghe", "Oslo");
            account.Deposit(100m, new DateTime(2024, 01, 10));

            Assert.Throws<ArgumentException>(() => account.Withdraw(150m, new DateTime(2024, 01, 11)));
        }

        [Test]
        public void Deposit_Throws_On_NonPositive()
        {
            SavingsAccount account = new("Reduan Azouaghe", "Oslo");

            Assert.Throws<ArgumentException>(() => account.Deposit(0m, new DateTime(2024, 01, 10)));
            Assert.Throws<ArgumentException>(() => account.Deposit(-10m, new DateTime(2024, 01, 10)));
        }

        [Test]
        public void Statement_As_README()
        {
            SavingsAccount account = new("Reduan Azouaghe", "Oslo");
            account.Deposit(1000m, new DateTime(2012, 01, 10));
            account.Deposit(2000m, new DateTime(2012, 01, 13));
            account.Withdraw(500m, new DateTime(2012, 01, 14));

            string actual = account.GenerateStatement().Replace("\r\n", "\n");
            string expected =
                "date       || credit  || debit  || balance\n" +
                "14/01/2012 ||         || 500.00 || 2500.00\n" +
                "13/01/2012 || 2000.00 ||        || 3000.00\n" +
                "10/01/2012 || 1000.00 ||        || 1000.00\n";

            Assert.AreEqual(expected, actual);
        }

        [Test]
        public void Validates_AccountHolder_And_Branch()
        {
            Assert.Throws<ArgumentException>(() => new SavingsAccount("", "Oslo"));
            Assert.Throws<ArgumentException>(() => new SavingsAccount("Reduan Azouaghe", ""));
        }
    }
}