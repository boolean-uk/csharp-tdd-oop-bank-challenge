using Boolean.CSharp.Main.Abstract;
using Boolean.CSharp.Main.Concrete.Transactional;
using Boolean.CSharp.Main.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boolean.CSharp.Main.Concrete.Accounts
{
    public class CurrentAccount : Account, ITransactionable
    {
        private ITransactionHandler _transactionHandler;

        public CurrentAccount(ITransactionHandler handler)
        {
            _transactionHandler = handler;
        }

        public List<OverdraftRequest> GetOverdraftRequests()
        {
            return this._overdraftRequests;
        }

        public void Deposit(decimal v)
        {
            throw new NotImplementedException();
        }

        public decimal GetBalance()
        {
            throw new NotImplementedException();
        }

        public void OverDraft(decimal v)
        {
            throw new NotImplementedException();
        }

        public void SetTransactionHandler(ITransactionHandler handler)
        {
            _transactionHandler = handler;
        }

        public void WithDraw(decimal v)
        {
            throw new NotImplementedException();
        }
    }
}
