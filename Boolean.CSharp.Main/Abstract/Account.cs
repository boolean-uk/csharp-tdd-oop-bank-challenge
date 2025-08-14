using Boolean.CSharp.Main.Concrete.Transactional;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Boolean.CSharp.Main.Enums;
using Boolean.CSharp.Main.Concrete.Accounts;

namespace Boolean.CSharp.Main.Abstract
{
    public abstract class Account
    {

        protected List<Transaction> _transactions = new List<Transaction>();
        private Guid _id;
        private AccountType _type;
        private Branch _branch;
        public Account(Branch branch)
        {
            _id = Guid.NewGuid();
            determineType();
            _branch = branch;
        }

        public Guid Id { get { return _id; } } 
        public AccountType Type { get { return _type; } }
        public Branch Branch { get { return _branch; } }

        private void determineType()
        {
            if (this is CurrentAccount)
            {
                _type = AccountType.Current;
            }
            else if (this is SavingAccount)
            {
                _type = AccountType.Saving;
            }      
            
        }

    }
}
