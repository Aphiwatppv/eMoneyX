using eMoneyXAnalysis.AnalysisRepo;
using eMoneyXAnalysis.Model;
using eMoneyXDataAccess.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace eMoneyX.Pages
{
    public class DashboardModel : PageModel
    {
        private readonly IMoneyXAnalysis _analysis;
        private readonly IMoneyXDataAccess _data; // used only for "Recent expenses" (simple top N)

        public TotalExpenseSummary? ExpenseSummary { get; set; }
        public IEnumerable<DailyExpenseStats> DailyExpenseStats { get; set; } = Enumerable.Empty<DailyExpenseStats>();
        public IEnumerable<TotalExpenseByCategory> ExpenseByCategory { get; set; } = Enumerable.Empty<TotalExpenseByCategory>();
        public IEnumerable<RecentExpenseRow> RecentExpenses { get; set; } = Enumerable.Empty<RecentExpenseRow>();

        public DashboardModel(IMoneyXAnalysis analysis, IMoneyXDataAccess data)
        {
            _analysis = analysis;
            _data = data;
        }

        public async Task OnGet()
        {
            // KPIs + charts
            ExpenseSummary = await _analysis.GetTotalExpenseSummary();
            DailyExpenseStats = await _analysis.GetDailyExpenseStats();           // current month
            ExpenseByCategory = await _analysis.GetTotalExpenseByCategory();      // this month

            // Top recent expenses (adjust SP name if yours differs)
            try
            {
                var rows = await _data.QueryMultipleRecordViaStoredProcedure<RecentExpenseRow, object>(
                    "dbo.sp_GetRecentExpenses",
                    new { TopN = 8 } // change TopN as you like
                );
                RecentExpenses = rows ?? Enumerable.Empty<RecentExpenseRow>();
            }
            catch
            {
                // If no SP exists yet, keep empty without breaking the page.
                RecentExpenses = Enumerable.Empty<RecentExpenseRow>();
            }
        }

        public sealed class RecentExpenseRow
        {
            public int ExpenseId { get; set; }
            public DateTime ExpenseDate { get; set; }
            public string CategoryName { get; set; } = "";
            public string CurrencyCode { get; set; } = "THB";
            public decimal Amount { get; set; }
            public string? Description { get; set; }
        }
    }
}
