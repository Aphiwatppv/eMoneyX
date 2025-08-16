using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eMoneyXExpense.Model
{
    public class ExpenseRecord
    {
        public int ExpenseId { get; set; }
        public int CategoryId { get; set; }      // Added property
        public int CurrencyId { get; set; }      // Added property
        public DateTime ExpenseDate { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public string CategoryName { get; set; }
        public string CurrencyCode { get; set; }
        public string CurrencyName { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
