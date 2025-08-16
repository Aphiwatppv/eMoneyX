using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eMoneyXExpense.Model
{
    public class MoneyXExpenseModel
    {
        public int ExpenseId { get; set; }
        public int IdUser { get; set; }
        public int CategoryId { get; set; }
        public int CurrencyId { get; set; }
        public DateTime ExpenseDate { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
