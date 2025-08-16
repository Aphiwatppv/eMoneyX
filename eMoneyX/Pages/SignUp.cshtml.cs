using eMoneyXAuthen.MoneyXAuthenRepo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace eMoneyX.Pages
{
    public class SignUpModel : PageModel
    {
        private readonly IMoneyXAuthen _moneyXAuthen;

        public SignUpModel(IMoneyXAuthen moneyXAuthen)
        {
            _moneyXAuthen = moneyXAuthen;
        }

        [BindProperty]
        public SignUpInputModel Input { get; set; }

        [TempData]
        public string Message { get; set; }

        public void OnGet()
        {
            // Initial GET request logic here, if needed.
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Message = "Please correct the highlighted errors.";
                return Page();
            }

            var response = await _moneyXAuthen.SignUpAsync(
                Input.Username,
                Input.LastName,
                Input.DateOfBirth,
                Input.Email,
                Input.Password
            );

            if (response.Status == "SUCCESS")
            {
                HttpContext.Session.SetString("UserToken", response.UserToken);
                Message = "Signup successful! Welcome.";

            
                return RedirectToPage("/Dashboard/Index");
            }

            Message = $"Signup failed: {response.Message}";
            return Page();
        }

        public class SignUpInputModel
        {
            public string Username { get; set; }

            public string LastName { get; set; }

            public DateTime DateOfBirth { get; set; }

            public string Email { get; set; }

            public string Password { get; set; }

            public string ConfirmPassword { get; set; }
        }
    }
}
