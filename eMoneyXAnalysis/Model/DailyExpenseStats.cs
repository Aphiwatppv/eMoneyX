using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eMoneyXAnalysis.Model
{
    public class DailyExpenseStats
    {
        public DateTime ExpenseDay { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal AverageExpense { get; set; }
    }

}
