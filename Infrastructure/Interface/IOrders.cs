using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IOrders
{
 void CreateOrder(Orders order, List<OrderItems> items);
    void UpdateOrderStatus(int orderId, int status);
    void DeleteOrder(int id);
    List<Orders> GetAllOrders();

    void GetTop5Products();
    void GetTotalRevenue();
    void GetTopUsersByOrders();
    void GetTopCategoriesByRevenue();
    void GetCriticalStockProducts();
}
