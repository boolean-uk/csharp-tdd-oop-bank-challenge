using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Boolean.CSharp.Main.Interfaces;

namespace Boolean.CSharp.Main.Concrete.Transactions
{
    public class BasicTransactionHandler : ITransactionHandler
    {
        public void ApproveOverdraw(decimal amount)
        {
            throw new NotImplementedException();
        }

        public void CalculateBalance()
        {
            throw new NotImplementedException();
        }

        public void Deposit(decimal amount)
        {
            throw new NotImplementedException();
        }

        public void RequestOverdraw(decimal amount)
        {
            throw new NotImplementedException();
        }

        public void WithDraw(decimal amount)
        {
            throw new NotImplementedException();
        }
    }
}
