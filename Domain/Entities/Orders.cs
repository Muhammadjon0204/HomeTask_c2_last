using System;

namespace Domain.Entities;

public class Orders
{

    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal Total_Amount { get; set; }
    public int OrderStatusId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime DeliveredAt { get; set; }

}
