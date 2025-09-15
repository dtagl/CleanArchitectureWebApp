using System.Data;
using Npgsql;

namespace Infrastructure.Data;

public interface IDBContext : IDisposable
{
    IDbConnection GetConnection();
}

public class DBContext : IDBContext
{
    private readonly string _connectionString;
    private IDbConnection? _dbConnection;

    public DBContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IDbConnection GetConnection()
    {
        if (_dbConnection == null || _dbConnection.State == ConnectionState.Closed)
        {
            _dbConnection = new NpgsqlConnection(_connectionString);
            _dbConnection.Open();
        }

        return _dbConnection;
    }

    public void Dispose()
    {
        if (_dbConnection != null)
        {
            _dbConnection.Dispose();
            _dbConnection = null;
        }
    }
}