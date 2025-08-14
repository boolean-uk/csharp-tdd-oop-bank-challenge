using Boolean.CSharp.Main.Concrete.Transactional;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boolean.CSharp.Main.Interfaces
{
    public interface ITransactionHandler
    {
        void Deposit(decimal amount, List<Transaction> t);

        void WithDraw(decimal amount, List<Transaction> t);

        Guid RequestOverdraft(decimal amount, List<Transaction> t);

        void ApproveOverdraft(List<Transaction> t, Guid id);

        decimal CalculateBalance(List<Transaction> t);

    }
}
