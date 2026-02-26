using Domain.Entities;
using Infrastructure.Interface;
using Npgsql;

namespace Infrastructure.Service;

public class ProductService : IProducts
{
    private const string connectionString =
        "Host=localhost;Database=comerce;Username=postgres;Port=5432;Password=mai2026";

    public void AddProduct(Products product)
    {
        try
        {
            if (product.Price <= 0)
            {
                Console.WriteLine(" Ошибка: Цена товара должна быть больше 0.");
                return;
            }
            if (product.Quantity < 0)
            {
                Console.WriteLine(" Ошибка: Количество товара не может быть отрицательным.");
                return;
            }

            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string sql = "INSERT INTO products(category_id, name, description, price, quantity) VALUES (@categoryId, @name, @description, @price, @quantity)";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("categoryId", product.CategoryId);
            command.Parameters.AddWithValue("name", product.Name);
            command.Parameters.AddWithValue("description", product.Description);
            command.Parameters.AddWithValue("price", product.Price);
            command.Parameters.AddWithValue("quantity", product.Quantity);
            command.ExecuteNonQuery();
            Console.WriteLine(" Товар успешно добавлен.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при добавлении товара: {ex.Message}");
        }
    }

    public void UpdateProduct(Products product)
    {
        try
        {
            if (product.Price <= 0)
            {
                Console.WriteLine(" Ошибка: Цена товара должна быть больше 0.");
                return;
            }
            if (product.Quantity < 0)
            {
                Console.WriteLine(" Ошибка: Количество товара не может быть отрицательным.");
                return;
            }

            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string sql = "UPDATE products SET category_id = @categoryId, name = @name, description = @description, price = @price, quantity = @quantity WHERE id = @id";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("categoryId", product.CategoryId);
            command.Parameters.AddWithValue("name", product.Name);
            command.Parameters.AddWithValue("description", product.Description);
            command.Parameters.AddWithValue("price", product.Price);
            command.Parameters.AddWithValue("quantity", product.Quantity);
            command.Parameters.AddWithValue("id", product.Id);
            command.ExecuteNonQuery();
            Console.WriteLine(" Товар успешно обновлён.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при обновлении товара: {ex.Message}");
        }
    }

    public void DeleteProduct(int id)
    {
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();

            string checkSql = "SELECT COUNT(*) FROM orderitems WHERE product_id = @id";
            using var checkCmd = new NpgsqlCommand(checkSql, connection);
            checkCmd.Parameters.AddWithValue("id", id);
            long count = (long)checkCmd.ExecuteScalar()!;
            if (count > 0)
            {
                Console.WriteLine(" Ошибка: Нельзя удалить товар, который присутствует в заказах.");
                return;
            }

            string sql = "DELETE FROM products WHERE id = @id";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            command.ExecuteNonQuery();
            Console.WriteLine(" Товар успешно удалён.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при удалении товара: {ex.Message}");
        }
    }

    public List<Products> GetAllProducts()
    {
        var products = new List<Products>();
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string sql = "SELECT * FROM products";
            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Products
                {
                    Id = reader.GetInt32(0),
                    CategoryId = reader.GetInt32(1),
                    Name = reader.GetString(2),
                    Description = reader.GetString(3),
                    Price = reader.GetDecimal(4),
                    Quantity = reader.GetInt32(5)
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при получении товаров: {ex.Message}");
        }
        return products;
    }
}