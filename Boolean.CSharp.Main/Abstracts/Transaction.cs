using System;
using Boolean.CSharp.Main.Enums;

namespace Boolean.CSharp.Main.Abstracts;
public abstract class Transaction(DateTime date, decimal amount, TransactionType type)
{
    public DateTime Date { get; } = date;
    public decimal Amount { get; } = amount;
    public TransactionType Type { get; } = type;
}