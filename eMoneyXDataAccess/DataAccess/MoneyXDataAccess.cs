using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;


namespace eMoneyXDataAccess.DataAccess;

public class MoneyXDataAccess : IMoneyXDataAccess
{
    private string _connectionString;


    public MoneyXDataAccess()
    {
        _connectionString =
                "Data Source=APHIWAT;" +
                "Initial Catalog=eMoneyXDB;" +
                "Integrated Security=True;" +
                "Persist Security Info=False;" +
                "Encrypt=True;" +
                "TrustServerCertificate=True;" +
                "MultipleActiveResultSets=False;" +
                "Connect Timeout=60;" +
                "Pooling=False;";
    }

    public async Task<T> QuerySingleRecordViaStoredProcedure<T, U>(string storedProcedure, U parameters)
    {
        using (IDbConnection connection = new SqlConnection(_connectionString))
        {
            var result = await connection.QueryFirstAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure,
            commandTimeout: 1200);
            return result;
        }
    }

    public async Task<IEnumerable<T>> QueryMultipleRecordViaStoredProcedure<T, U>(string storedProcedure, U parameters)
    {
        using (IDbConnection connection = new SqlConnection(_connectionString))
        {
            var result = await connection.QueryAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure,
            commandTimeout: 1200);
            return result;
        }
    }

    public async Task<int> ExecutedViaStoredProcedure<U>(string storedProcedure, U parameters) // Return rows affected
    {
        using (IDbConnection connection = new SqlConnection(_connectionString))
        {
            var result = await connection.ExecuteAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure,
            commandTimeout: 1200);
            return result;
        }
    }



}
