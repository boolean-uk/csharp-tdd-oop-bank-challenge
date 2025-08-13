using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boolean.CSharp.Main.Concrete.Transactional
{
    public class Transaction
    {
        private Guid _id;
        private decimal _amount;
        public Transaction()
        {
            _id = Guid.NewGuid();
        }

        public Guid Id { get { return _id; } }
        public decimal Amount { get { return _amount; } }

    }
}
