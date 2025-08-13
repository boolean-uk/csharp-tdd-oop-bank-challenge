
using Boolean.CSharp.Main.Abstracts;
using Boolean.CSharp.Main.Enums;

namespace Boolean.CSharp.Main.Classes;

public class OverdraftRequest(DateTime date, decimal amount)
{
    public DateTime Date { get; } = date;
    public decimal Amount { get; } = amount;
    public bool Approved { get; set; } = false;
}
