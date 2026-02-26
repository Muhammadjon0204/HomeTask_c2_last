using System.Collections;
using Dapper;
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
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();

            string sql = "INSERT INTO users(fullname, email, phone, address) VALUES (@fullname, @email, @phone, @address)";
            int result = connection.Execute(sql,user);
            Console.WriteLine(" Пользователь успешно добавлен.");
    }

    public void UpdateUser(Users user)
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
            int result = connection.Execute(sql,user);
            Console.WriteLine(" Пользователь успешно обновлён.");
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
            int command = connection.Execute(sql, id);
            Console.WriteLine(" Пользователь успешно удалён.");
        }
        catch (Exception ex)
        {
           System.Console.WriteLine("Ошибка при удалении пользователя: {0}", ex.Message);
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
            users = connection.Query<Users>(sql).ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при получении пользователей: {ex.Message}");
        }
            return users;
    }
}