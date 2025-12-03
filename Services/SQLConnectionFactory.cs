using System;
using MySql.Data.MySqlClient;

namespace DEMOPROJ.Services;

public class SQLConnectionFactory
{
    private readonly string _connectionString;

    public SQLConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public MySqlConnection Create()
    {
        return new MySqlConnection(_connectionString);
    }
}
