using eMoneyXAnalysis.Model;
using eMoneyXDataAccess.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eMoneyXAnalysis.AnalysisRepo
{
    public class MoneyXAnalysis : IMoneyXAnalysis
    {
        private readonly IMoneyXDataAccess _moneyXDataAccess;

        public MoneyXAnalysis(IMoneyXDataAccess moneyXDataAccess)
        {
            _moneyXDataAccess = moneyXDataAccess;
        }

        /// <summary>
        /// Returns multiple rows representing daily expense stats for the current month.
        /// </summary>
        public async Task<IEnumerable<DailyExpenseStats>> GetDailyExpenseStats()
        {
            var result = await _moneyXDataAccess.QueryMultipleRecordViaStoredProcedure<DailyExpenseStats, dynamic>(
                "dbo.sp_GetDailyExpenseStatsCurrentMonth",
                null
            );
            return result ?? Enumerable.Empty<DailyExpenseStats>();
        }

        /// <summary>
        /// Returns multiple rows, each row containing total expense by category for the current month.
        /// </summary>
        public async Task<IEnumerable<TotalExpenseByCategory>> GetTotalExpenseByCategory()
        {
            var result = await _moneyXDataAccess.QueryMultipleRecordViaStoredProcedure<TotalExpenseByCategory, dynamic>(
                "dbo.sp_GetTotalExpenseByCategoryCurrentMonth",
                null
            );
            return result ?? Enumerable.Empty<TotalExpenseByCategory>();
        }

        /// <summary>
        /// Returns a single row with total expenses for current year, month, week, and day.
        /// </summary>
        public async Task<TotalExpenseSummary> GetTotalExpenseSummary()
        {
            var result = await _moneyXDataAccess.QuerySingleRecordViaStoredProcedure<TotalExpenseSummary, dynamic>(
                "dbo.sp_GetTotalExpenseSummaryCurrentPeriods",
                null
            );
            return result ?? new TotalExpenseSummary();
        }

        /// <summary>
        /// Returns multiple rows for the current year,
        /// each row containing the total and average expenses for a given month.
        /// </summary>
        public async Task<IEnumerable<MonthlyExpenseStats>> GetTotalMonthlyExpenseStats()
        {
            var result = await _moneyXDataAccess.QueryMultipleRecordViaStoredProcedure<MonthlyExpenseStats, dynamic>(
                "dbo.sp_GetMonthlyExpenseStatsCurrentYear",
                null
            );
            return result ?? Enumerable.Empty<MonthlyExpenseStats>();
        }

        /// <summary>
        /// NEW: Returns daily totals per day based on the selected category and optional date range (inclusive).
        /// Expects a stored procedure that returns [ExpenseDay(date), TotalExpense(decimal)] rows.
        /// </summary>
        public async Task<IEnumerable<DailyTotalByCategoryPoint>> GetDailyTotalByCategoryAsync(
            string category, DateTime? from, DateTime? to)
        {
            if (string.IsNullOrWhiteSpace(category))
                return Enumerable.Empty<DailyTotalByCategoryPoint>();

            var param = new
            {
                Category = category,
                FromDate = from, // can be null; SP should handle default range (e.g. current month)
                ToDate = to
            };

            var result = await _moneyXDataAccess.QueryMultipleRecordViaStoredProcedure<DailyTotalByCategoryPoint, object>(
                "dbo.sp_GetDailyTotalByCategory", // << create/point to this SP
                param
            );

            return result?.OrderBy(r => r.ExpenseDay) ?? Enumerable.Empty<DailyTotalByCategoryPoint>();
        }
    }
}
