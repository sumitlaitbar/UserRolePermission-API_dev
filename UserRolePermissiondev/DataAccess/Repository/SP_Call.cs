
using Dapper;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using UserRolePermissiondev.DataAccess.Data;
using UserRolePermissiondev.DataAccess.Repository.IRepository;

namespace UserRolePermissiondev.DataAccess.Repository
{
    public class SP_Call : ISP_Call
    {
        private readonly string _connectionString;

        public SP_Call(ApplicationDbContext db)
        {
            _connectionString = db.Database
                .GetDbConnection()
                .ConnectionString;
        }

        public void Dispose()
        {
            // No DbContext or connection is owned by this class.
            GC.SuppressFinalize(this);
        }

        // Execute stored procedure or function
        public int Execute(
            string procedureOrFunctionName,
            DynamicParameters? param = null,
            bool isFunction = false)
        {
            using var sqlCon = new OracleConnection(_connectionString);

            sqlCon.Open();

            var parameterNames = param?.ParameterNames
                ?? Enumerable.Empty<string>();

            string sql;

            if (isFunction)
            {
                sql = $"SELECT {procedureOrFunctionName}({string.Join(", ", parameterNames.Select(p => ":" + p))}) FROM dual";
            }
            else
            {
                sql = $"BEGIN {procedureOrFunctionName}({string.Join(", ", parameterNames.Select(p => ":" + p))}); END;";
            }

            return sqlCon.Execute(sql, param);
        }

        // Get list of results
        public IEnumerable<dynamic> GetList(
            string procedureOrFunctionName,
            DynamicParameters? param = null,
            bool isFunction = false)
        {
            using var sqlCon = new OracleConnection(_connectionString);

            sqlCon.Open();

            var parameterNames = param?.ParameterNames
                ?? Enumerable.Empty<string>();

            string sql;

            if (isFunction)
            {
                sql = $"SELECT * FROM TABLE({procedureOrFunctionName}({string.Join(", ", parameterNames.Select(p => ":" + p))}))";
            }
            else
            {
                sql = $"BEGIN {procedureOrFunctionName}({string.Join(", ", parameterNames.Select(p => ":" + p))}); END;";
            }

            return sqlCon.Query<dynamic>(sql, param).ToList();
        }

        // Get multiple result sets
        public Tuple<IEnumerable<T1>, IEnumerable<T2>> List<T1, T2>(
            string procedureName,
            DynamicParameters? param = null)
        {
            using var sqlCon = new OracleConnection(_connectionString);

            sqlCon.Open();

            using var multi = sqlCon.QueryMultiple(
                procedureName,
                param,
                commandType: CommandType.StoredProcedure);

            var item1 = multi.Read<T1>().ToList();
            var item2 = multi.Read<T2>().ToList();

            return new Tuple<IEnumerable<T1>, IEnumerable<T2>>(
                item1,
                item2);
        }

        // Get one record from stored procedure
        public T? OneRecord<T>(
            string procedureName,
            DynamicParameters? param = null)
        {
            using var sqlCon = new OracleConnection(_connectionString);

            sqlCon.Open();

            return sqlCon.Query<T>(
                procedureName,
                param,
                commandType: CommandType.StoredProcedure
            ).FirstOrDefault();
        }

        // Get a single record
        public T? Single<T>(
            string procedureName,
            DynamicParameters? param = null)
        {
            using var sqlCon = new OracleConnection(_connectionString);

            sqlCon.Open();

            return sqlCon.Query<T>(
                procedureName,
                param,
                commandType: CommandType.StoredProcedure
            ).FirstOrDefault();
        }

        // Get Oracle sequence value
        public long GetSequence(string sql)
        {
            try
            {
                using var sqlCon = new OracleConnection(_connectionString);

                sqlCon.Open();

                var result = sqlCon.ExecuteScalar(sql);

                return Convert.ToInt64(result);
            }
            catch (OracleException ex)
            {
                Console.WriteLine($"OracleException: {ex.Message}");
                throw;
            }
        }
    }
}
