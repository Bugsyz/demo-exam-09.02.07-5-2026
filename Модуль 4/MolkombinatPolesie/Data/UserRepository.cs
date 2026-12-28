using Microsoft.Data.SqlClient;
using MolkombinatPolesie.Models;

namespace MolkombinatPolesie.Data;

public class UserRepository
{
    private const string SelectSql =
        @"SELECT п.КодПользователя, п.Логин, п.КодРоли, р.Наименование, п.Заблокирован
          FROM Пользователи п
          JOIN Роли р ON р.КодРоли = п.КодРоли";

    public List<User> GetAll()
    {
        var users = new List<User>();
        using var connection = Database.Open();
        using var command = new SqlCommand(SelectSql + " ORDER BY п.Логин", connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            users.Add(ReadUser(reader));
        }

        return users;
    }

    public User? FindByLogin(string login)
    {
        using var connection = Database.Open();
        using var command = new SqlCommand(SelectSql + " WHERE п.Логин = @login", connection);
        command.Parameters.AddWithValue("@login", login);
        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            return ReadUser(reader);
        }

        return null;
    }

    public bool CheckPassword(int userId, string password)
    {
        using var connection = Database.Open();
        using var command = new SqlCommand(
            @"SELECT COUNT(*) FROM Пользователи
              WHERE КодПользователя = @id AND Пароль = HASHBYTES('SHA2_256', @password)", connection);
        command.Parameters.AddWithValue("@id", userId);
        command.Parameters.AddWithValue("@password", password);
        return (int)command.ExecuteScalar() > 0;
    }

    // +1 к ошибкам, на третьей блокируем
    public void AddFailedAttempt(int userId)
    {
        using var connection = Database.Open();
        using var command = new SqlCommand(
            @"UPDATE Пользователи
              SET НеудачныеПопытки = НеудачныеПопытки + 1,
                  Заблокирован = CASE WHEN НеудачныеПопытки + 1 >= 3 THEN 1 ELSE Заблокирован END
              WHERE КодПользователя = @id", connection);
        command.Parameters.AddWithValue("@id", userId);
        command.ExecuteNonQuery();
    }

    public void ResetFailedAttempts(int userId)
    {
        using var connection = Database.Open();
        using var command = new SqlCommand(
            "UPDATE Пользователи SET НеудачныеПопытки = 0 WHERE КодПользователя = @id", connection);
        command.Parameters.AddWithValue("@id", userId);
        command.ExecuteNonQuery();
    }

    public void Add(User user, string password)
    {
        using var connection = Database.Open();
        using var command = new SqlCommand(
            @"INSERT INTO Пользователи (Логин, Пароль, КодРоли, Заблокирован)
              VALUES (@login, HASHBYTES('SHA2_256', @password), @roleId, @blocked)", connection);
        command.Parameters.AddWithValue("@login", user.Login);
        command.Parameters.AddWithValue("@password", password);
        command.Parameters.AddWithValue("@roleId", user.RoleId);
        command.Parameters.AddWithValue("@blocked", user.IsBlocked);
        command.ExecuteNonQuery();
    }

    // пустой пароль значит, что его не меняем
    public void Update(User user, string password)
    {
        using var connection = Database.Open();
        using var command = new SqlCommand(
            @"UPDATE Пользователи
              SET Логин = @login,
                  Пароль = CASE WHEN @password = '' THEN Пароль ELSE HASHBYTES('SHA2_256', @password) END,
                  КодРоли = @roleId,
                  Заблокирован = @blocked,
                  НеудачныеПопытки = CASE WHEN @blocked = 0 THEN 0 ELSE НеудачныеПопытки END
              WHERE КодПользователя = @id", connection);
        command.Parameters.AddWithValue("@id", user.Id);
        command.Parameters.AddWithValue("@login", user.Login);
        command.Parameters.AddWithValue("@password", password);
        command.Parameters.AddWithValue("@roleId", user.RoleId);
        command.Parameters.AddWithValue("@blocked", user.IsBlocked);
        command.ExecuteNonQuery();
    }

    private static User ReadUser(SqlDataReader reader)
    {
        var user = new User();
        user.Id = reader.GetInt32(0);
        user.Login = reader.GetString(1);
        user.RoleId = reader.GetInt32(2);
        user.RoleName = reader.GetString(3);
        user.IsBlocked = reader.GetBoolean(4);
        return user;
    }
}
