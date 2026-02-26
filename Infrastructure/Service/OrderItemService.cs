using Domain.Entities;
using Infrastructure.Interface;
using Npgsql;

namespace Infrastructure.Service;

public class OrderItemService : IOrderItems
{
    private const string connectionString =
        "Host=localhost;Database=comerce;Username=postgres;Port=5432;Password=mai2026";

    public List<OrderItems> GetItemsByOrderId(int orderId)
    {
        var items = new List<OrderItems>();
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string sql = "SELECT id, product_id, order_id, quantity, amount FROM orderitems WHERE order_id = @orderId";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("orderId", orderId);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new OrderItems
                {
                    Id = reader.GetInt32(0),
                    ProductId = reader.GetInt32(1),
                    OrderId = reader.GetInt32(2),
                    Quantity = reader.GetInt32(3),
                    Amount = reader.GetDecimal(4)
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при получении позиций заказа: {ex.Message}");
        }
        return items;
    }
}