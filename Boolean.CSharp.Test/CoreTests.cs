using Boolean.CSharp.Main;
using NUnit.Framework;
using System.Reflection.Metadata.Ecma335;

namespace Boolean.CSharp.Test
{
        public class AccountTests
        {
            [Test]
            public void CreateCurrentAccount()
            {
                // Arrange
                var customerName = "Mona";

                // Act
                var account = new CurrentAccount(customerName);

                // Assert
                // Checks that the account object was created, the name is set, the balance is zero, and the account number is generated
                Assert.That(account, Is.Not.Null);
                Assert.That(account.CustomerName, Is.EqualTo(customerName));
                Assert.That(account.Balance, Is.EqualTo(0m));
                Assert.That(account.AccountNumber, Is.Not.EqualTo(Guid.Empty));
            }

            [Test]
            public void CreateSavingsAccount()
            {
                // Arrange
                var customerName = "Sarah";

                // Act
                var account = new SavingsAccount(customerName);

                // Assert
                // Checks that the account object was created, name is set , balance is zero, and account number is generated
                Assert.That(account, Is.Not.Null);
                Assert.That(account.CustomerName, Is.EqualTo(customerName));
                Assert.That(account.Balance, Is.EqualTo(0m));
                Assert.That(account.AccountNumber, Is.Not.EqualTo(Guid.Empty));
            }

            [Test]
            public void GetBankStatements()
            {
                // Arrange
                var account = new CurrentAccount("Mona");
                account.Deposit(1000m);
                account.Deposit(2000m);
                account.Withdraw(500m);
                var printer = new BankStatementPrinter();

                // Act
                var statement = printer.Print(account.GetTransactionHistory());

                // Assert
                var lines = statement.Split(Environment.NewLine);
                // Checks that the statement has the expected number of lines
                Assert.That(lines.Length, Is.EqualTo(4));
                Assert.That(lines[0], Is.EqualTo("date || credit || debit || balance"));
                StringAssert.Contains("||  || 500.00 || 2500.00", lines[1]);
                StringAssert.Contains("|| 2000.00 ||  || 3000.00", lines[2]);
                StringAssert.Contains("|| 1000.00 ||  || 1000.00", lines[3]);
            }

            [Test]
            public void ManageDepositAndWithdraw()
            {
                // Arrange
                var account = new CurrentAccount("Mona");

                // Act
                account.Deposit(1000m);
                account.Withdraw(250m);

                // Assert
                // Checks that the final balance after deposit and withdrawal is correct
                Assert.That(account.Balance, Is.EqualTo(750m));
                var history = account.GetTransactionHistory();

                // Checks that there are exactly two transactions in history
                Assert.That(history.Count, Is.EqualTo(2));

                // Checks that the first transaction was a credit of 1000
                Assert.That(history[0].Type, Is.EqualTo(TransactionType.Credit));
                Assert.That(history[0].Amount, Is.EqualTo(1000m));

                // Checks that the second transaction was a debit of 250
                Assert.That(history[1].Type, Is.EqualTo(TransactionType.Debit));
                Assert.That(history[1].Amount, Is.EqualTo(250m));
            }
        }
    }
