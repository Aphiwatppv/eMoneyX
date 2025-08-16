using eMoneyXAuthen.Model;
using eMoneyXDataAccess.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eMoneyXAuthen.MoneyXAuthenRepo
{
    public class MoneyXAuthen : IMoneyXAuthen
    {
        private readonly IMoneyXDataAccess _moneyXDataAccess;

        public MoneyXAuthen(IMoneyXDataAccess moneyXDataAccess)
        {
            _moneyXDataAccess = moneyXDataAccess;
        }

        public async Task<SignUpResponse> SignUpAsync(
            string username,
            string lastName,
            DateTime dateOfBirth,
            string email,
            string password)
        {
            return await _moneyXDataAccess
                .QuerySingleRecordViaStoredProcedure<SignUpResponse, dynamic>(
                    storedProcedure: "dbo.uspSignUp",
                    parameters: new
                    {
                        Username = username,
                        LastName = lastName,
                        DateOfBirth = dateOfBirth,
                        Email = email,
                        Password = password
                    });
        }

        public async Task<SignInResponse> SignInAsync(string username, string password)
        {
            return await _moneyXDataAccess
                .QuerySingleRecordViaStoredProcedure<SignInResponse, dynamic>(
                    storedProcedure: "dbo.uspSignIn",
                    parameters: new
                    {
                        Username = username,
                        Password = password
                    });
        }

        public async Task<UserByTokenResponse> GetUserByTokenAsync(string userToken)
        {
            return await _moneyXDataAccess
                .QuerySingleRecordViaStoredProcedure<UserByTokenResponse, dynamic>(
                    storedProcedure: "dbo.uspGetUserByToken",
                    parameters: new { UserToken = userToken });
        }
    }
}
