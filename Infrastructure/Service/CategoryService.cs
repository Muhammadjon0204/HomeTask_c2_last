using Domain.Entities;
using Infrastructure.Interface;
using Npgsql;

namespace Infrastructure.Service;

public class CategoryService : ICategories
{
    private const string connectionString =
        "Host=localhost;Database=comerce;Username=postgres;Port=5432;Password=mai2026";

    public void AddCategory(Categories category)
    {
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();

            string checkSql = "SELECT COUNT(*) FROM categories WHERE name = @name";
            using var checkCmd = new NpgsqlCommand(checkSql, connection);
            checkCmd.Parameters.AddWithValue("name", category.Name);
            long count = (long)checkCmd.ExecuteScalar()!;
            if (count > 0)
            {
                Console.WriteLine(" Ошибка: Категория с таким названием уже существует.");
                return;
            }

            string sql = "INSERT INTO categories(name, isActive) VALUES (@name, @isActive)";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("name", category.Name);
            command.Parameters.AddWithValue("isActive", category.IsActive);
            command.ExecuteNonQuery();
            Console.WriteLine(" Категория успешно добавлена.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при добавлении категории: {ex.Message}");
        }
    }

    public void UpdateCategory(Categories category)
    {
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();

            string checkSql = "SELECT COUNT(*) FROM categories WHERE name = @name AND id != @id";
            using var checkCmd = new NpgsqlCommand(checkSql, connection);
            checkCmd.Parameters.AddWithValue("name", category.Name);
            checkCmd.Parameters.AddWithValue("id", category.Id);
            long count = (long)checkCmd.ExecuteScalar()!;
            if (count > 0)
            {
                Console.WriteLine("Ошибка: Категория с таким названием уже существует.");
                return;
            }

            string sql = "UPDATE categories SET name = @name, isActive = @isActive WHERE id = @id";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("name", category.Name);
            command.Parameters.AddWithValue("isActive", category.IsActive);
            command.Parameters.AddWithValue("id", category.Id);
            command.ExecuteNonQuery();
            Console.WriteLine(" Категория успешно обновлена.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при обновлении категории: {ex.Message}");
        }
    }

    public void DeleteCategory(int id)
    {
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();

            string checkSql = "SELECT COUNT(*) FROM products WHERE category_id = @id";
            using var checkCmd = new NpgsqlCommand(checkSql, connection);
            checkCmd.Parameters.AddWithValue("id", id);
            long count = (long)checkCmd.ExecuteScalar()!;
            if (count > 0)
            {
                Console.WriteLine(" Ошибка: Нельзя удалить категорию, в которой есть товары.");
                return;
            }

            string sql = "DELETE FROM categories WHERE id = @id";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            command.ExecuteNonQuery();
            Console.WriteLine(" Категория успешно удалена.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при удалении категории: {ex.Message}");
        }
    }

    public void DeactivateCategory(int id)
    {
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();

            string checkSql = "SELECT COUNT(*) FROM products WHERE category_id = @id AND quantity > 0";
            using var checkCmd = new NpgsqlCommand(checkSql, connection);
            checkCmd.Parameters.AddWithValue("id", id);
            long count = (long)checkCmd.ExecuteScalar()!;
            if (count > 0)
            {
                Console.WriteLine(" Ошибка: Нельзя деактивировать категорию с активными товарами.");
                return;
            }

            string sql = "UPDATE categories SET isActive = false WHERE id = @id";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            command.ExecuteNonQuery();
            Console.WriteLine(" Категория деактивирована.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при деактивации категории: {ex.Message}");
        }
    }

    public List<Categories> GetAllCategories()
    {
        var categories = new List<Categories>();
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string sql = "SELECT * FROM categories";
            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                categories.Add(new Categories
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    IsActive = reader.GetBoolean(2)
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при получении категорий: {ex.Message}");
        }
        return categories;
    }
}