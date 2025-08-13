using Boolean.CSharp.Main;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boolean.CSharp.Test
{
    public class ExtensionsTests
    {
        [Test]
        public void CalculateBalanceFromHistory()
        {
            // Arrange
            var account = new CurrentAccount("Mona");
            account.Deposit(1000m);
            account.Withdraw(300m);
            account.Deposit(250m);

            // Act
            var history = account.GetTransactionHistory();
            var computed = history.Sum(t => t.Type == TransactionType.Credit ? t.Amount : -t.Amount);
            var reported = account.Balance;

            // Assert
            // Ensures reported balance equals sum of transaction history
            Assert.That(reported, Is.EqualTo(computed));
        }

        [Test]
        public void AssociateAccountWithBranch()
        {
            // Arrange
            var account = new SavingsAccount("Ola");

            // Act
            account.AssignBranch(BranchType.Bergen);

            // Assert
            // Ensures account holds the assigned branch
            Assert.That(account.Branch, Is.EqualTo(BranchType.Bergen));
        }

        [Test]
        public void RequestOverdraft_Pending()
        {
            // Arrange
            var account = new CurrentAccount("Mona");

            // Act
            var request = account.RequestOverdraft(2000m);

            // Assert
            // Ensures a request object is created
            Assert.That(request, Is.Not.Null);
            // Ensures requested limit is stored
            Assert.That(request.Limit, Is.EqualTo(2000m));
            // Ensures initial status is Pending
            Assert.That(request.Status, Is.EqualTo(OverdraftStatus.Pending));
        }

        [Test]
        public void ApproveOverdraft()
        {
            // Arrange
            var account = new CurrentAccount("Mona");
            account.Deposit(500m);
            var request = account.RequestOverdraft(1000m);

            // Act
            account.ApproveOverdraft(request);
            account.Withdraw(1200m); // 500 - 1200 = -700 (within limit)

            // Assert
            // Ensures balance can go negative within approved limit
            Assert.That(account.Balance, Is.EqualTo(-700m));

            // Act + Assert
            // Ensures withdrawing past the limit is blocked
            Assert.Throws<InvalidOperationException>(() => account.Withdraw(400m)); // would be -1100
        }

        [Test]
        public void RejectOverdraft()
        {
            // Arrange
            var account = new CurrentAccount("Mona");
            account.Deposit(300m);
            var request = account.RequestOverdraft(500m);

            // Act
            account.RejectOverdraft(request);

            // Assert
            // Ensures status is Rejected
            Assert.That(request.Status, Is.EqualTo(OverdraftStatus.Rejected));
            // Ensures overdraft is not allowed when rejected
            Assert.Throws<InvalidOperationException>(() => account.Withdraw(400m));
        }
    }
}

