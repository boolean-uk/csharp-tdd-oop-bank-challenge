using Boolean.CSharp.Main.Classes;
using NUnit.Framework;

namespace Boolean.CSharp.Test
{
    [TestFixture]
    public class ExtensionTests
    {
        [Test]
        public void ApproveOverdraft_Without_Pending_Request_Throws()
        {
            OverdraftAccount account = new("Reduan Azouaghe", "Oslo");
            Assert.Throws<InvalidOperationException>(() => account.ApproveOverdraft());
        }

        [Test]
        public void Overdraft_Allows_Withdrawal_Up_To_Limit_And_Blocks_Exceed()
        {
            // Coverage: 100, Balance 100
            OverdraftAccount account = new OverdraftAccount("Reduan Azouaghe", "Oslo");
            account.Deposit(100m, new DateTime(2024, 01, 10));

            // Coverage: 300, Balance 100
            account.RequestOverdraft(200m, new DateTime(2024, 01, 11));
            account.ApproveOverdraft();

            // Coverage: 50, Balance -150
            account.Withdraw(250m, new DateTime(2024, 01, 12));

            // Sanity
            Assert.AreEqual(-150m, account.Balance());
            Assert.Throws<ArgumentException>(() => account.Withdraw(251m, new DateTime(2024, 01, 13)));
        }
    }
}
