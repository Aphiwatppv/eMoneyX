using eMoneyXExpense.Model;

namespace eMoneyXExpense.MoneyXExpenseRepo
{
    public interface IMoneyXCurrency
    {
        Task<int> AddCurrency(Currency currency);
        Task<int> DeleteCurrency(int currencyId);
        Task<IEnumerable<Currency>> GetCurrencies();
        Task<int> UpdateCurrency(Currency currency);
    }
}