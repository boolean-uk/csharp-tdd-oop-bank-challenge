using Boolean.CSharp.Main.Abstract;
using Boolean.CSharp.Main.Enums;
using Boolean.CSharp.Main.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boolean.CSharp.Main.Concrete.Accounts
{
    public class SavingAccount : Account, ITransactionable
    {
        private ITransactionHandler _transactionHandler;
        public SavingAccount(ITransactionHandler handler)
        {
            
            _transactionHandler = handler;
        }

        public void Deposit(decimal amount)
        {
            throw new NotImplementedException();
        }

        public void SetTransactionHandler(ITransactionHandler handler)
        {
            _transactionHandler = handler;
        }

        public void WithDraw(decimal amount)
        {
            throw new NotImplementedException();
        }
    }
}
