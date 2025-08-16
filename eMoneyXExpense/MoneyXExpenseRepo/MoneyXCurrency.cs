using eMoneyXDataAccess.DataAccess;
using eMoneyXExpense.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eMoneyXExpense.MoneyXExpenseRepo
{
    public class MoneyXCurrency : IMoneyXCurrency
    {
        private readonly IMoneyXDataAccess _moneyXDataAccess;

        public MoneyXCurrency(IMoneyXDataAccess moneyXDataAccess)
        {
            _moneyXDataAccess = moneyXDataAccess;
        }

        public async Task<int> AddCurrency(Currency currency)
        {
            var parameters = new
            {
                currency.CurrencyCode,
                currency.CurrencyName
            };

            return await _moneyXDataAccess.QuerySingleRecordViaStoredProcedure<int, dynamic>(
                "dbo.sp_eMoneyXInsertCurrency",
                parameters);
        }

        public async Task<int> UpdateCurrency(Currency currency)
        {
            var parameters = new
            {
                currency.CurrencyId,
                currency.CurrencyCode,
                currency.CurrencyName
            };

            return await _moneyXDataAccess.ExecutedViaStoredProcedure(
                "dbo.sp_eMoneyXUpdateCurrency",
                parameters);
        }

        public async Task<int> DeleteCurrency(int currencyId)
        {
            var parameters = new { CurrencyId = currencyId };

            return await _moneyXDataAccess.ExecutedViaStoredProcedure(
                "dbo.sp_eMoneyXDeleteCurrency",
                parameters);
        }

        public async Task<IEnumerable<Currency>> GetCurrencies()
        {
            return await _moneyXDataAccess.QueryMultipleRecordViaStoredProcedure<Currency, dynamic>(
                "dbo.sp_eMoneyXGetCurrencies",
                null);
        }
    }
}
