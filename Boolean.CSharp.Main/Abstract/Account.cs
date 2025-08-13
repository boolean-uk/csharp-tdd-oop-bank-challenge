using Boolean.CSharp.Main.Concrete.Transactional;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Boolean.CSharp.Main.Enums;

namespace Boolean.CSharp.Main.Abstract
{
    public abstract class Account
    {

        protected List<OverdraftRequest> _overdraftRequests = new List<OverdraftRequest>();
        protected List<Transaction> _transactions = new List<Transaction>();
        private Guid _id;
        protected AccountType? _type;
        public Account()
        {
            _id = Guid.NewGuid();
            
        }

        public Guid Id { get { return _id; } } 
        public AccountType? Type { get { return _type; } }

        

    }
}
