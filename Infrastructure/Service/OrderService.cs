using System;
using Domain.Entities;
using Infrastructure.Interface;
using Npgsql;

namespace Infrastructure.Service;

public class OrderService : IOrders
{

  private const string connectionString =
        "Host=localhost;Database=comerce;Username=postgres;Port=5432;Password=mai2026";

    public void CreateOrder(Orders order, List<OrderItems> items)
    {
        try
        {
            if (items == null || items.Count == 0)
            {
                Console.WriteLine(" Ошибка: Заказ должен содержать хотя бы один товар.");
                return;
            }

            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                string userCheckSql = "SELECT COUNT(*) FROM users WHERE id = @userId";
                using var userCheckCmd = new NpgsqlCommand(userCheckSql, connection, transaction);
                userCheckCmd.Parameters.AddWithValue("userId", order.UserId);
                long userCount = (long)userCheckCmd.ExecuteScalar()!;
                if (userCount == 0)
                {
                    Console.WriteLine(" Ошибка: Пользователь не найден.");
                    transaction.Rollback();
                    return;
                }

                decimal totalAmount = 0;
                foreach (var item in items)
                {
                    string productSql = "SELECT price, quantity FROM products WHERE id = @productId";
                    using var productCmd = new NpgsqlCommand(productSql, connection, transaction);
                    productCmd.Parameters.AddWithValue("productId", item.ProductId);
                    using var reader = productCmd.ExecuteReader();

                    if (!reader.Read())
                    {
                        Console.WriteLine($" Ошибка: Товар с ID {item.ProductId} не найден.");
                        transaction.Rollback();
                        return;
                    }

                    decimal price = reader.GetDecimal(0);
                    int stockQty = reader.GetInt32(1);
                    reader.Close();

                    if (stockQty < item.Quantity)
                    {
                        Console.WriteLine($" Ошибка: Недостаточно товара (ID={item.ProductId}). На складе: {stockQty}, запрошено: {item.Quantity}.");
                        transaction.Rollback();
                        return;
                    }

                    item.Amount = price * item.Quantity;
                    totalAmount += item.Amount;
                }

                order.Total_Amount = totalAmount;
                order.OrderStatusId = 0;
                order.CreatedAt = DateTime.Now;

                string insertOrderSql = @"INSERT INTO orders(user_id, total_amount, status, created_at)
                                          VALUES (@userId, @totalAmount, @status, @createdAt)
                                          RETURNING id";
                using var insertOrderCmd = new NpgsqlCommand(insertOrderSql, connection, transaction);
                insertOrderCmd.Parameters.AddWithValue("userId", order.UserId);
                insertOrderCmd.Parameters.AddWithValue("totalAmount", order.Total_Amount);
                insertOrderCmd.Parameters.AddWithValue("status", order.OrderStatusId);
                insertOrderCmd.Parameters.AddWithValue("createdAt", order.CreatedAt);
                int newOrderId = (int)insertOrderCmd.ExecuteScalar()!;

                foreach (var item in items)
                {
                    string insertItemSql = @"INSERT INTO orderitems(product_id, order_id, quantity, amount)
                                             VALUES (@productId, @orderId, @quantity, @amount)";
                    using var insertItemCmd = new NpgsqlCommand(insertItemSql, connection, transaction);
                    insertItemCmd.Parameters.AddWithValue("productId", item.ProductId);
                    insertItemCmd.Parameters.AddWithValue("orderId", newOrderId);
                    insertItemCmd.Parameters.AddWithValue("quantity", item.Quantity);
                    insertItemCmd.Parameters.AddWithValue("amount", item.Amount);
                    insertItemCmd.ExecuteNonQuery();

                    string updateStockSql = "UPDATE products SET quantity = quantity - @qty WHERE id = @productId";
                    using var updateStockCmd = new NpgsqlCommand(updateStockSql, connection, transaction);
                    updateStockCmd.Parameters.AddWithValue("qty", item.Quantity);
                    updateStockCmd.Parameters.AddWithValue("productId", item.ProductId);
                    updateStockCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                Console.WriteLine($"Заказ #{newOrderId} успешно создан. Сумма: {totalAmount:C}");
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при создании заказа: {ex.Message}");
        }
    }

    public void UpdateOrderStatus(int orderId, int status)
    {
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();

            string sql = status == 2
                ? "UPDATE orders SET status = @status, delivered_at = @deliveredAt WHERE id = @id"
                : "UPDATE orders SET status = @status WHERE id = @id";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("status", status);
            command.Parameters.AddWithValue("id", orderId);
            if (status == 2)
                command.Parameters.AddWithValue("deliveredAt", DateTime.Now);

            command.ExecuteNonQuery();
            string statusName = status switch { 0 => "pending", 1 => "in delivery", 2 => "delivered", _ => "unknown" };
            Console.WriteLine($"Статус заказа #{orderId} изменён на '{statusName}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при обновлении статуса заказа: {ex.Message}");
        }
    }

    public void DeleteOrder(int id)
    {
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            string deleteItemsSql = "DELETE FROM orderitems WHERE order_id = @id";
            using var deleteItemsCmd = new NpgsqlCommand(deleteItemsSql, connection, transaction);
            deleteItemsCmd.Parameters.AddWithValue("id", id);
            deleteItemsCmd.ExecuteNonQuery();

            string deleteOrderSql = "DELETE FROM orders WHERE id = @id";
            using var deleteOrderCmd = new NpgsqlCommand(deleteOrderSql, connection, transaction);
            deleteOrderCmd.Parameters.AddWithValue("id", id);
            deleteOrderCmd.ExecuteNonQuery();

            transaction.Commit();
            Console.WriteLine(" Заказ успешно удалён.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка при удалении заказа: {ex.Message}");
        }
    }

    public List<Orders> GetAllOrders()
    {
        var orders = new List<Orders>();
        try
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string sql = "SELECT id, user_id, total_amount, status, created_at, delivered_at FROM orders";
            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                orders.Add(new Orders
                {
                    Id = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    Total_Amount = reader.GetDecimal(2),
                    OrderStatusId = reader.GetInt32(3),
                    CreatedAt = reader.GetDateTime(4),
                    DeliveredAt = reader.GetDateTime(5)
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении заказов: {ex.Message}");
        }
        return orders;
    }
public void GetTop5Products()
    {
        try
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string sql = @"
                SELECT p.id, p.name, SUM(oi.quantity) AS total_sold
                FROM orderitems oi
                JOIN products p ON oi.product_id = p.id
                JOIN orders o ON oi.order_id = o.id
                WHERE o.status = 2
                GROUP BY p.id, p.name
                ORDER BY total_sold DESC
                LIMIT 5";
            var command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteReader();

            Console.WriteLine("\nТоп-5 самых продаваемых товаров:");
            Console.WriteLine($"{"product_id",-12} {"name",-25} {"total_sold",-10}");
            Console.WriteLine(new string('-', 50));
            while (reader.Read())
                Console.WriteLine($"{reader.GetInt32(0),-12} {reader.GetString(1),-25} {reader.GetInt64(2),-10}");

            connection.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    public void GetTotalRevenue()
    {
        try
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string sql = "SELECT SUM(total_amount) FROM orders WHERE status = 2";
            var command = new NpgsqlCommand(sql, connection);
            var result = command.ExecuteScalar();
            decimal revenue = result == DBNull.Value ? 0 : Convert.ToDecimal(result);

            Console.WriteLine("\nОбщая выручка магазина:");
            Console.WriteLine($"{"total_revenue",-15}");
            Console.WriteLine(new string('-', 20));
            Console.WriteLine($"{revenue,-15:F2}");

            connection.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка: {ex.Message}");
        }
    }

    public void GetTopUsersByOrders()
    {
        try
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string sql = @"
                SELECT u.id, u.fullname, COUNT(o.id) AS orders_count
                FROM orders o
                JOIN users u ON o.user_id = u.id
                GROUP BY u.id, u.fullname
                ORDER BY orders_count DESC
                LIMIT 10";
            var command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteReader();

            Console.WriteLine("\nПользователи с наибольшим числом заказов:");
            Console.WriteLine($"{"user_id",-10} {"fullname",-30} {"orders_count",-12}");
            Console.WriteLine(new string('-', 55));
            while (reader.Read())
                Console.WriteLine($"{reader.GetInt32(0),-10} {reader.GetString(1),-30} {reader.GetInt64(2),-12}");

            connection.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка: {ex.Message}");
        }
    }

    public void GetTopCategoriesByRevenue()
    {
        try
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string sql = @"
                SELECT c.id, c.name, SUM(oi.amount) AS revenue
                FROM orderitems oi
                JOIN products p ON oi.product_id = p.id
                JOIN categories c ON p.category_id = c.id
                JOIN orders o ON oi.order_id = o.id
                WHERE o.status = 2
                GROUP BY c.id, c.name
                ORDER BY revenue DESC";
            var command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteReader();

            Console.WriteLine("\n Категории с наибольшим доходом:");
            Console.WriteLine($"{"category_id",-13} {"name",-25} {"revenue",-12}");
            Console.WriteLine(new string('-', 53));
            while (reader.Read())
                Console.WriteLine($"{reader.GetInt32(0),-13} {reader.GetString(1),-25} {reader.GetDecimal(2),-12:F2}");

            connection.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка: {ex.Message}");
        }
    }

    public void GetCriticalStockProducts()
    {
        try
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string sql = "SELECT id, name, quantity FROM products WHERE quantity <= 5 ORDER BY quantity ASC";
            var command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteReader();

            Console.WriteLine("\n Товары с критическим остатком (≤ 5):");
            Console.WriteLine($"{"product_id",-12} {"name",-25} {"quantity",-10}");
            Console.WriteLine(new string('-', 50));
            while (reader.Read())
                Console.WriteLine($"{reader.GetInt32(0),-12} {reader.GetString(1),-25} {reader.GetInt32(2),-10}");

            connection.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка: {ex.Message}");
        }
    }

}
