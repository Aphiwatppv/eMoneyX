using eMoneyXAuthen.MoneyXAuthenRepo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace eMoneyX.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IMoneyXAuthen _moneyXAuthen;
        public IndexModel(IMoneyXAuthen moneyXAuthen)
        {
            _moneyXAuthen = moneyXAuthen;
        }

        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Password { get; set; }

        [TempData]
        public string Message { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostSignInAsync()
        {
            if (!ModelState.IsValid)
            {
                Message = "Please enter valid credentials.";
                return Page();
            }

            var response = await _moneyXAuthen.SignInAsync(Username, Password);
            if (response.Status == "SUCCESS")
            {
                // Store token in session.
                HttpContext.Session.SetString("UserToken", response.UserToken);

                // Retrieve user details and serialize to JSON.
                var user = await _moneyXAuthen.GetUserByTokenAsync(response.UserToken);

                if (user != null)
                {
                    HttpContext.Session.SetString("CurrentUser", JsonSerializer.Serialize(user));
                    return RedirectToPage("/Expenses");
                }
                else
                {
                    Message = "Invalid credentials.";
                    return Page();
                }

                }

            Message = $"Login failed: {response.Message}";
            return Page();
        }

        public IActionResult OnPostSignOut()
        {
            // Clear session data.
            HttpContext.Session.Remove("UserToken");
            HttpContext.Session.Remove("CurrentUser");

            Message = "Successfully logged out.";
            return RedirectToPage("/Index");
        }
    }
}
