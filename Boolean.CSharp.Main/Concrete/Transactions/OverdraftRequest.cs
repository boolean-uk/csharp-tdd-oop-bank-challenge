using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boolean.CSharp.Main.Concrete.Transactional
{
    public class OverdraftRequest
    {
        private bool _approved = false;
        private decimal _amount;
        private Guid _id;

        public OverdraftRequest(decimal amount)
        {
            _amount = amount;
            _id = Guid.NewGuid();
        }

        public bool Approved { get { return _approved; } set { _approved = value; } }

        public decimal Amount { get { return _amount; } set { _amount = value; } }

        public Guid Id { get { return _id; } }

        public void Approve()
        {
            throw new NotImplementedException();
        }
    }
}
