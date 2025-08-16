
namespace eMoneyXDataAccess.DataAccess
{
    public interface IMoneyXDataAccess
    {
        Task<int> ExecutedViaStoredProcedure<U>(string storedProcedure, U parameters);
        Task<IEnumerable<T>> QueryMultipleRecordViaStoredProcedure<T, U>(string storedProcedure, U parameters);
        Task<T> QuerySingleRecordViaStoredProcedure<T, U>(string storedProcedure, U parameters);
    }
}