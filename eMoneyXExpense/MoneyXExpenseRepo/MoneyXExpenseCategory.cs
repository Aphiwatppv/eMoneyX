using eMoneyXDataAccess.DataAccess;
using eMoneyXExpense.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eMoneyXExpense.MoneyXExpenseRepo
{
    public class MoneyXExpenseCategory : IMoneyXExpenseCategory
    {
        private readonly IMoneyXDataAccess _moneyXDataAccess;

        public MoneyXExpenseCategory(IMoneyXDataAccess moneyXDataAccess)
        {
            _moneyXDataAccess = moneyXDataAccess;
        }

        public async Task<int> AddCategory(ExpenseCategory category)
        {
            var parameters = new { category.CategoryName };

            return await _moneyXDataAccess.QuerySingleRecordViaStoredProcedure<int, dynamic>(
                "dbo.sp_eMoneyXInsertExpenseCategory",
                parameters);
        }

        public async Task<int> UpdateCategory(ExpenseCategory category)
        {
            var parameters = new
            {
                category.CategoryId,
                category.CategoryName
            };

            return await _moneyXDataAccess.ExecutedViaStoredProcedure(
                "dbo.sp_eMoneyXUpdateExpenseCategory",
                parameters);
        }

        public async Task<int> DeleteCategory(int categoryId)
        {
            var parameters = new { CategoryId = categoryId };

            return await _moneyXDataAccess.ExecutedViaStoredProcedure(
                "dbo.sp_eMoneyXDeleteExpenseCategory",
                parameters);
        }

        public async Task<IEnumerable<ExpenseCategory>> GetCategories()
        {
            return await _moneyXDataAccess.QueryMultipleRecordViaStoredProcedure<ExpenseCategory, dynamic>(
                "dbo.sp_eMoneyXGetExpenseCategories",
                null);
        }
    }
}
