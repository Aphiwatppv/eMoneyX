using eMoneyXExpense.Model;

namespace eMoneyXExpense.MoneyXExpenseRepo
{
    public interface IMoneyXExpenseCategory
    {
        Task<int> AddCategory(ExpenseCategory category);
        Task<int> DeleteCategory(int categoryId);
        Task<IEnumerable<ExpenseCategory>> GetCategories();
        Task<int> UpdateCategory(ExpenseCategory category);
    }
}