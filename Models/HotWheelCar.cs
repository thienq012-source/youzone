namespace youzone.Models;

public class HotWheelCar
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string Category { get; set; } = "Mainline";
    public int Year { get; set; } = DateTime.Now.Year;
    public decimal Price { get; set; }
    public string Condition { get; set; } = "Mint";
    public string Scale { get; set; } = "1:64";
    public string Color { get; set; } = string.Empty;
    public int Stock { get; set; } = 1;
    public string ImageUrl { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SellerName { get; set; } = "Official Store";
    public bool IsUserUploaded { get; set; }
}

public class OrderModel
{
    public string OrderId { get; set; } = "HW-" + Random.Shared.Next(100000, 999999);
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<OrderItemDetail> Items { get; set; } = new();
}

public class OrderItemDetail
{
    public int CarId { get; set; }
    public string CarName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
}
