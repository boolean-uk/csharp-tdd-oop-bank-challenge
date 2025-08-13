using Boolean.CSharp.Main.Classes;

SavingsAccount sa = new("Reduan Azouaghe", "Oslo");

sa.Deposit(1000m, new DateTime(2012, 1, 10));
sa.Deposit(2000m, new DateTime(2012, 1, 13));
sa.Withdraw(500m, new DateTime(2012, 1, 14));



Console.WriteLine(sa.GenerateStatement());