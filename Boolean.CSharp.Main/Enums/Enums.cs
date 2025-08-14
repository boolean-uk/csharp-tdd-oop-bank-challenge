using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boolean.CSharp.Main.Enums
{
    public enum AccountType
    {
        Current,
        Saving,
    }

    public enum Branch
    {
        Bristol,
        Bovington,
        Dorchester,
        Portsmouth,
        York
    }

    public enum TransactionType
    {
        Debit, Credit, OverDraft
    }
}
