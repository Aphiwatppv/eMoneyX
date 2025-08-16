using eMoneyXDataAccess.DataAccess;
using eMoneyXExpense.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eMoneyXExpense.MoneyXExpenseRepo
{
    public class MoneyXExpense : IMoneyXExpense
    {
        private readonly IMoneyXDataAccess _moneyXDataAccess;

        public MoneyXExpense(IMoneyXDataAccess moneyXDataAccess)
        {
            _moneyXDataAccess = moneyXDataAccess;
        }

        public async Task<int> AddExpense(MoneyXExpenseModel expense)
        {
            var parameters = new
            {
                expense.IdUser,
                expense.CategoryId,
                expense.CurrencyId,
                expense.ExpenseDate,
                expense.Amount,
                expense.Description
            };

            return await _moneyXDataAccess.QuerySingleRecordViaStoredProcedure<int, dynamic>(
                "dbo.sp_eMoneyXInsertExpense",
                parameters);
        }

        public async Task<int> UpdateExpense(MoneyXExpenseModel expense)
        {
            var parameters = new
            {
                expense.ExpenseId,
                expense.CategoryId,
                expense.CurrencyId,
                expense.ExpenseDate,
                expense.Amount,
                expense.Description
            };

            return await _moneyXDataAccess.ExecutedViaStoredProcedure(
                "dbo.sp_eMoneyXUpdateExpense",
                parameters);
        }

        public async Task<int> DeleteExpense(int expenseId)
        {
            var parameters = new { ExpenseId = expenseId };

            return await _moneyXDataAccess.ExecutedViaStoredProcedure(
                "dbo.sp_eMoneyXDeleteExpense",
                parameters);
        }

        public async Task<IEnumerable<ExpenseRecord>> GetExpensesByUser(int idUser)
        {
            var parameters = new { IdUser = idUser };

            return await _moneyXDataAccess.QueryMultipleRecordViaStoredProcedure<ExpenseRecord, dynamic>(
                "dbo.sp_eMoneyXGetExpensesByUser",
                parameters);
        }
    }
}
