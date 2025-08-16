using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eMoneyXAnalysis.Model
{
    public class TotalExpenseSummary
    {
        public decimal TotalExpenseCurrentYear { get; set; }
        public decimal TotalExpenseCurrentMonth { get; set; }
        public decimal TotalExpenseCurrentWeek { get; set; }
        public decimal TotalExpenseCurrentDay { get; set; }
    }

}
