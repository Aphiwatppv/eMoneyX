using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eMoneyXAnalysis.Model
{
    public class MonthlyExpenseStats
    {
        public string MonthName { get; set; }
        public int MonthNumber { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal AverageExpense { get; set; }
    }

}
