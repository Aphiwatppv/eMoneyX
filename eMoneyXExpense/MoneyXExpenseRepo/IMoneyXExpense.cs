using eMoneyXExpense.Model;

namespace eMoneyXExpense.MoneyXExpenseRepo
{
    public interface IMoneyXExpense
    {
        Task<int> AddExpense(MoneyXExpenseModel expense);
        Task<int> DeleteExpense(int expenseId);
        Task<IEnumerable<ExpenseRecord>> GetExpensesByUser(int idUser);
        Task<int> UpdateExpense(MoneyXExpenseModel expense);
    }
}