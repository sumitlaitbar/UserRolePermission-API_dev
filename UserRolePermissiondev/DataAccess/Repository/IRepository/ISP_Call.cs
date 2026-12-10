
using Dapper;

namespace UserRolePermissiondev.DataAccess.Repository.IRepository
{
    public interface ISP_Call : IDisposable
    {
        int Execute(
            string procedureOrFunctionName,
            DynamicParameters? param = null,
            bool isFunction = false);

        IEnumerable<dynamic> GetList(
            string procedureOrFunctionName,
            DynamicParameters? param = null,
            bool isFunction = false);

        Tuple<IEnumerable<T1>, IEnumerable<T2>> List<T1, T2>(
            string procedureName,
            DynamicParameters? param = null);

        T? OneRecord<T>(
            string procedureName,
            DynamicParameters? param = null);

        T? Single<T>(
            string procedureName,
            DynamicParameters? param = null);

        long GetSequence(string sql);
    }
}
