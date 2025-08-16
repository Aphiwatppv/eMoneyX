using eMoneyXAuthen.Model;

namespace eMoneyXAuthen.MoneyXAuthenRepo
{
    public interface IMoneyXAuthen
    {
        Task<UserByTokenResponse> GetUserByTokenAsync(string userToken);
        Task<SignInResponse> SignInAsync(string username, string password);
        Task<SignUpResponse> SignUpAsync(string username, string lastName, DateTime dateOfBirth, string email, string password);
    }
}