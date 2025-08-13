using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boolean.CSharp.Main.Interfaces
{
    public interface ITransactionHandler
    {
        void Deposit(decimal amount);

        void WithDraw(decimal amount);

        void RequestOverdraw(decimal amount);

        void ApproveOverdraw(decimal amount);

        void CalculateBalance();

    }
}
