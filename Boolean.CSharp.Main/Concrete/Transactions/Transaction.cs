using Boolean.CSharp.Main.Enums;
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
        private DateTime _created;
        private bool _approved;
        private TransactionType _type;
        private decimal _newBalance;
        public Transaction(decimal amount, TransactionType type, decimal newbalance)
        {
            _amount = amount;
            _id = Guid.NewGuid();
            _created = DateTime.Now;
            _approved = false;
            _type = type;
            _newBalance = newbalance;

        }

        public Guid Id { get { return _id; } }
        public decimal Amount { get { return _amount; } }
        public DateTime Created { get { return _created; } }

        public bool Approved { get { return _approved; } }

        public TransactionType Type { get { return _type; } }

        public decimal NewBalance { get { return _newBalance; } }  

        public void Approve()
        {
            _approved = true;
        }

    }
}
