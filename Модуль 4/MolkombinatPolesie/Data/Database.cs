using Microsoft.Data.SqlClient;

namespace MolkombinatPolesie.Data;

public static class Database
{
    // для другого сервера поменять значение Server
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=MolkombinatPolesie;Trusted_Connection=True;TrustServerCertificate=True";

    public static SqlConnection Open()
    {
        var connection = new SqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }
}
