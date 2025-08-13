using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boolean.CSharp.Main
{
    public enum OverdraftStatus 
    { 
        Pending, 
        Approved, 
        Rejected 
    }

    public class OverdraftRequest
    {
        public decimal Limit { get; }
        public OverdraftStatus Status { get; internal set; } = OverdraftStatus.Pending;

        public OverdraftRequest(decimal limit)
        {
            Limit = limit;
        }
    }
}
