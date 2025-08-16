using eMoneyXAnalysis.Model;

namespace eMoneyXAnalysis.AnalysisRepo
{
    public interface IMoneyXAnalysis
    {
        Task<IEnumerable<DailyExpenseStats>> GetDailyExpenseStats();
        Task<IEnumerable<TotalExpenseByCategory>> GetTotalExpenseByCategory();
        Task<TotalExpenseSummary> GetTotalExpenseSummary();
        Task<IEnumerable<MonthlyExpenseStats>> GetTotalMonthlyExpenseStats();

        // NEW: daily totals per day for a selected category within an optional date range (inclusive)
        Task<IEnumerable<DailyTotalByCategoryPoint>> GetDailyTotalByCategoryAsync(
            string category, DateTime? from, DateTime? to);
    }
}