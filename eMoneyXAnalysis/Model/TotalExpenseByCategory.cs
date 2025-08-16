using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eMoneyXAnalysis.Model
{
    public class TotalExpenseByCategory
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal TotalExpense { get; set; }
    }

}
