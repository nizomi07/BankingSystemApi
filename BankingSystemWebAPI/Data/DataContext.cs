using Npgsql;

namespace BankingSystemWebAPI.Data;

public class DataContext
{
    private string connectionString =
        "Host=localhost;Port=5432;Database=firstProject;Username=postgres;Password=1zz4tull0_";
    
    public NpgsqlConnection GetConnection() => new NpgsqlConnection(connectionString);
}