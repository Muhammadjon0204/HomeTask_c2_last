using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IOrderItems
{
    List<OrderItems> GetItemsByOrderId(int orderId);

}
