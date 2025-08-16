using eMoneyXAuthen.Model;
using eMoneyXAuthen.MoneyXAuthenRepo;
using eMoneyXExpense.Model;
using eMoneyXExpense.MoneyXExpenseRepo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace eMoneyX.Pages
{
    public class ExpensesModel : PageModel
    {
        private readonly IMoneyXExpense _moneyXExpense;
        private readonly IMoneyXCurrency _moneyXCurrency;
        private readonly IMoneyXExpenseCategory _moneyXExpenseCategory;
        private readonly IMoneyXAuthen _moneyXAuthen;

        public ExpensesModel(
            IMoneyXExpense moneyXExpense,
            IMoneyXCurrency moneyXCurrency,
            IMoneyXExpenseCategory moneyXExpenseCategory,
            IMoneyXAuthen moneyXAuthen)
        {
            _moneyXExpense = moneyXExpense;
            _moneyXCurrency = moneyXCurrency;
            _moneyXExpenseCategory = moneyXExpenseCategory;
            _moneyXAuthen = moneyXAuthen;
        }

        [BindProperty]
        public MoneyXExpenseModel NewExpense { get; set; } = new MoneyXExpenseModel();

        [BindProperty]
        public MoneyXExpenseModel UpdatedExpense { get; set; } = new MoneyXExpenseModel();

        public IEnumerable<ExpenseRecord> Expenses { get; set; } = new List<ExpenseRecord>();
        public List<SelectListItem> CategoryList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> CurrencyList { get; set; } = new List<SelectListItem>();

        [BindProperty]
        public string CategoryName { get; set; }

        [BindProperty]
        public string CurrencyCode { get; set; }

        [BindProperty]
        public string CurrencyName { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
                return RedirectToPage("/Index");

            await LoadData(user.IdUser);
            return Page();
        }

        public async Task<IActionResult> OnPostAddExpenseAsync()
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (user == null)
                    return RedirectToPage("/Index");

                NewExpense.IdUser = user.IdUser;
                await _moneyXExpense.AddExpense(NewExpense);
                TempData["SuccessMessage"] = "Expense added successfully.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to add expense.";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateExpenseAsync()
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (user == null)
                    return RedirectToPage("/Index");

                UpdatedExpense.IdUser = user.IdUser;
                await _moneyXExpense.UpdateExpense(UpdatedExpense);
                TempData["SuccessMessage"] = "Expense updated successfully.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to update expense.";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteExpenseAsync(int expenseId)
        {
            try
            {
                await _moneyXExpense.DeleteExpense(expenseId);
                TempData["SuccessMessage"] = "Expense deleted successfully.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to delete expense.";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddCategoryAsync()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(CategoryName))
                {
                    await _moneyXExpenseCategory.AddCategory(new ExpenseCategory { CategoryName = CategoryName });
                    TempData["SuccessMessage"] = "Category added successfully.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to add category.";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddCurrencyAsync()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(CurrencyCode) && !string.IsNullOrWhiteSpace(CurrencyName))
                {
                    await _moneyXCurrency.AddCurrency(new Currency
                    {
                        CurrencyCode = CurrencyCode,
                        CurrencyName = CurrencyName
                    });
                    TempData["SuccessMessage"] = "Currency added successfully.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to add currency.";
            }
            return RedirectToPage();
        }

        private async Task LoadData(int userId)
        {
            Expenses = await _moneyXExpense.GetExpensesByUser(userId);

            var categories = await _moneyXExpenseCategory.GetCategories();
            CategoryList = categories.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            }).ToList();

            var currencies = await _moneyXCurrency.GetCurrencies();
            CurrencyList = currencies.Select(c => new SelectListItem
            {
                Value = c.CurrencyId.ToString(),
                Text = c.CurrencyCode
            }).ToList();
        }

        private async Task<UserByTokenResponse> GetCurrentUserAsync()
        {
            var userToken = HttpContext.Session.GetString("UserToken");
            if (string.IsNullOrEmpty(userToken))
                return null;

            var user = await _moneyXAuthen.GetUserByTokenAsync(userToken);
            if (user == null)
                HttpContext.Session.Remove("UserToken");

            return user;
        }
    }
}
