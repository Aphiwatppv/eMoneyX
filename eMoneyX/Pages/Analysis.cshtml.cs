using eMoneyXAnalysis.AnalysisRepo;
using eMoneyXAnalysis.Model;
using eMoneyXAuthen.Model;
using eMoneyXAuthen.MoneyXAuthenRepo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace eMoneyX.Pages
{
    public class AnalysisModel : PageModel
    {
        private readonly IMoneyXAnalysis _moneyXAnalysis;

        // Data for the page
        public IEnumerable<DailyExpenseStats> DailyExpenseStats { get; set; } = Enumerable.Empty<DailyExpenseStats>();
        public IEnumerable<TotalExpenseByCategory> ExpenseByCategory { get; set; } = Enumerable.Empty<TotalExpenseByCategory>();
        public TotalExpenseSummary? ExpenseSummary { get; set; }
        public IEnumerable<MonthlyExpenseStats> MonthlyExpenseStats { get; set; } = Enumerable.Empty<MonthlyExpenseStats>();

        public AnalysisModel(IMoneyXAnalysis moneyXAnalysis)
        {
            _moneyXAnalysis = moneyXAnalysis;
        }

        public async Task OnGet()
        {
            DailyExpenseStats = await _moneyXAnalysis.GetDailyExpenseStats();
            ExpenseByCategory = await _moneyXAnalysis.GetTotalExpenseByCategory();
            ExpenseSummary = await _moneyXAnalysis.GetTotalExpenseSummary();
            MonthlyExpenseStats = await _moneyXAnalysis.GetTotalMonthlyExpenseStats();
        }

        /// <summary>
        /// GET /Analysis?handler=DailyByCategory&category=Food&from=2025-08-01&to=2025-08-16
        /// Returns JSON: { labels: ["yyyy-MM-dd",...], totals: [decimal,...] }
        /// </summary>
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> OnGetDailyByCategoryAsync(string category, DateTime? from, DateTime? to)
        {
            if (string.IsNullOrWhiteSpace(category))
                return BadRequest(new { error = "category is required" });

            // Requires IMoneyXAnalysis.GetDailyTotalByCategoryAsync to be implemented in your repo
            var rows = await _moneyXAnalysis.GetDailyTotalByCategoryAsync(category, from, to);

            var labels = rows.Select(r => r.ExpenseDay.ToString("yyyy-MM-dd")).ToArray();
            var totals = rows.Select(r => Math.Round(r.TotalExpense, 2)).ToArray();

            return new JsonResult(new { labels, totals });
        }
    }
}