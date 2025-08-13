using Boolean.CSharp.Main.Abstracts;
using Boolean.CSharp.Main.Enums;

namespace Boolean.CSharp.Main.Classes;

public class StandardTransaction(DateTime date, decimal amount, TransactionType type) : Transaction(date, amount, type)
{
    
}