using Domain.Entities;
using Infrastructure.Interface;
using Npgsql;

namespace Infrastructure.Service;

public class UserService : IUsers
{
    private const string connectionString =
        "Host=localhost;Database=comerce;Username=postgres;Port=5432;Password=mai2026";

    public void AddUser(Users user)
    {
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();

            string checkSql = "SELECT COUNT(*) FROM users WHERE email = @email OR phone = @phone";
            using var checkCmd = new NpgsqlCommand(checkSql, connection);
            checkCmd.Parameters.AddWithValue("email", user.Email);
            checkCmd.Parameters.AddWithValue("phone", user.Phone);
            long count = (long)checkCmd.ExecuteScalar()!;
            if (count > 0)
            {
                Console.WriteLine(" Ошибка: Пользователь с таким email или телефоном уже существует.");
                return;
            }

            string sql = "INSERT INTO users(fullname, email, phone, address) VALUES (@fullname, @email, @phone, @address)";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("fullname", user.FullName);
            command.Parameters.AddWithValue("email", user.Email);
            command.Parameters.AddWithValue("phone", user.Phone);
            command.Parameters.AddWithValue("address", user.Address);
            command.ExecuteNonQuery();
            Console.WriteLine(" Пользователь успешно добавлен.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при добавлении пользователя: {ex.Message}");
        }
    }

    public void UpdateUser(Users user)
    {
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();

            string checkSql = "SELECT COUNT(*) FROM users WHERE (email = @email OR phone = @phone) AND id != @id";
            using var checkCmd = new NpgsqlCommand(checkSql, connection);
            checkCmd.Parameters.AddWithValue("email", user.Email);
            checkCmd.Parameters.AddWithValue("phone", user.Phone);
            checkCmd.Parameters.AddWithValue("id", user.Id);
            long count = (long)checkCmd.ExecuteScalar()!;
            if (count > 0)
            {
                Console.WriteLine(" Ошибка: Email или телефон уже используется другим пользователем.");
                return;
            }

            string sql = "UPDATE users SET fullname = @fullname, email = @email, phone = @phone, address = @address WHERE id = @id";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("fullname", user.FullName);
            command.Parameters.AddWithValue("email", user.Email);
            command.Parameters.AddWithValue("phone", user.Phone);
            command.Parameters.AddWithValue("address", user.Address);
            command.Parameters.AddWithValue("id", user.Id);
            command.ExecuteNonQuery();
            Console.WriteLine(" Пользователь успешно обновлён.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при обновлении пользователя: {ex.Message}");
        }
    }

    public void DeleteUser(int id)
    {
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();

            string checkSql = "SELECT COUNT(*) FROM orders WHERE user_id = @id";
            using var checkCmd = new NpgsqlCommand(checkSql, connection);
            checkCmd.Parameters.AddWithValue("id", id);
            long count = (long)checkCmd.ExecuteScalar()!;
            if (count > 0)
            {
                Console.WriteLine(" Ошибка: Нельзя удалить пользователя, у которого есть заказы.");
                return;
            }

            string sql = "DELETE FROM users WHERE id = @id";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            command.ExecuteNonQuery();
            Console.WriteLine(" Пользователь успешно удалён.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при удалении пользователя: {ex.Message}");
        }
    }

    public List<Users> GetAllUsers()
    {
        var users = new List<Users>();
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string sql = "SELECT * FROM users";
            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new Users
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Email = reader.GetString(2),
                    Phone = reader.GetString(3),
                    Address = reader.GetString(4)
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при получении пользователей: {ex.Message}");
        }
        return users;
    }
}