using Microsoft.Data.SqlClient;
using MolkombinatPolesie.Models;

namespace MolkombinatPolesie.Data;

public class RoleRepository
{
    public List<Role> GetAll()
    {
        var roles = new List<Role>();
        using var connection = Database.Open();
        using var command = new SqlCommand("SELECT КодРоли, Наименование FROM Роли", connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var role = new Role();
            role.Id = reader.GetInt32(0);
            role.Name = reader.GetString(1);
            roles.Add(role);
        }

        return roles;
    }
}
