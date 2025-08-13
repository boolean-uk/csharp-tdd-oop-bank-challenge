using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Boolean.CSharp.Main
{
    public class BankStatementPrinter
    { 
        public string Print(IEnumerable<Transaction> transactions)
        {
            var lines = new List<string> { "date || credit || debit || balance" };

            foreach (var t in transactions.OrderByDescending(t => t.Date))
            {
                string date = t.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                string credit = t.Type == TransactionType.Credit
                    ? t.Amount.ToString("F2", CultureInfo.InvariantCulture)
                    : "";
                string debit = t.Type == TransactionType.Debit
                    ? t.Amount.ToString("F2", CultureInfo.InvariantCulture)
                    : "";
                string balance = t.Balance.ToString("F2", CultureInfo.InvariantCulture);

                lines.Add($"{date} || {credit} || {debit} || {balance}");
            }

            return string.Join(Environment.NewLine, lines);
        }
    }
    

}
