

using Boolean.CSharp.Main.Concrete.Accounts;
using Boolean.CSharp.Main.Concrete.Transactions;
using Boolean.CSharp.Main.Enums;

BasicTransactionHandler handler = new BasicTransactionHandler();
CurrentAccount account = new(handler, Branch.Bristol);

account.Deposit(3000);
account.WithDraw(1500);
account.WithDraw(500);
account.Deposit(500);
account.WithDraw(1500);
Guid id = account.OverDraft(500);
account.approveOverDraft(id);
account.Deposit(3000);
account.WithDraw(1500);
account.WithDraw(500);
account.WithDraw(1000);

account.WriteStatement();

BasicTransactionHandler handler2 = new BasicTransactionHandler();
SavingAccount account2 = new(handler, Branch.Bovington);

account2.Deposit(1700);
account2.WithDraw(1500);
account2.Deposit(2000);
account2.WithDraw(1000);
account2.WithDraw(200);
account2.WithDraw(540);
Guid id2 = account.OverDraft(500);
account2.approveOverDraft(id);
account2.Deposit(1800);
account2.WithDraw(1000);
account2.WithDraw(200);

account2.WriteStatement();

