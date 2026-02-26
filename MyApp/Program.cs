using Domain.Entities ;
using Infrastructure.Service ;


var userService = new UserService();
var categoryService = new CategoryService();
var productService = new ProductService();
var orderService = new OrderService();

userService.AddUser(new Users
{
    FullName = "Ali Karimov",
    Email = "ali@gmail.com",
    Phone = "+992001234567",
    Address = "Dushanbe, Rudaki 10"
});

userService.AddUser(new Users
{
    FullName = "John Smith",
    Email = "john@gmail.com",
    Phone = "+992009876543",
    Address = "Dushanbe, Sino 5"
});

Console.WriteLine("\n--- Все пользователи ---");
var users = userService.GetAllUsers();
foreach (var u in users)
    Console.WriteLine($"{u.Id} | {u.FullName} | {u.Email} | {u.Phone}");

categoryService.AddCategory(new Categories { Name = "Smartphones", IsActive = true });
categoryService.AddCategory(new Categories { Name = "Accessories", IsActive = true });

Console.WriteLine("\n--- Все категории ---");
var categories = categoryService.GetAllCategories();
foreach (var c in categories)
    Console.WriteLine($"{c.Id} | {c.Name} | Активна: {c.IsActive}");

productService.AddProduct(new Products
{
    CategoryId = 1,
    Name = "iPhone 13",
    Description = "Apple iPhone 13 128GB",
    Price = 999.99m,
    Quantity = 50
});

productService.AddProduct(new Products
{
    CategoryId = 2,
    Name = "USB Cable",
    Description = "Type-C Cable 1m",
    Price = 9.99m,
    Quantity = 3
});

Console.WriteLine("\n--- Все товары ---");
var products = productService.GetAllProducts();
foreach (var p in products)
    Console.WriteLine($"{p.Id} | {p.Name} | Цена: {p.Price} | Остаток: {p.Quantity}");


var order = new Orders { UserId = 1 };
var items = new List<OrderItems>
{
    new OrderItems { ProductId = 1, Quantity = 2 },
    new OrderItems { ProductId = 2, Quantity = 1 }
};

orderService.CreateOrder(order, items);

orderService.UpdateOrderStatus(1, 2);

Console.WriteLine("\n--- Все заказы ---");
var orders = orderService.GetAllOrders();
foreach (var o in orders)
{
    string status = o.OrderStatusId switch { 0 => "pending", 1 => "in delivery", 2 => "delivered", _ => "?" };
    Console.WriteLine($"{o.Id} | UserID: {o.UserId} | Сумма: {o.Total_Amount} | Статус: {status}");
}

orderService.GetTop5Products();
orderService.GetTotalRevenue();
orderService.GetCriticalStockProducts();


