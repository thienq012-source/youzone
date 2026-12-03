using System.Collections.Concurrent;
using youzone.Models;

namespace youzone.Services;

public class DiecastCatalogService
{
    private readonly List<HotWheelCar> _cars = new();
    private readonly ConcurrentBag<OrderModel> _orders = new();
    private int _nextId = 10;

    public DiecastCatalogService()
    {
        SeedCars();
    }

    public IReadOnlyList<HotWheelCar> GetAllCars() => _cars;

    public HotWheelCar? GetCarById(int id) => _cars.FirstOrDefault(c => c.Id == id);

    public IEnumerable<HotWheelCar> QueryCars(string? search = null, string? category = null)
    {
        var query = _cars.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLowerInvariant();
            query = query.Where(c =>
                c.Name.ToLowerInvariant().Contains(s) ||
                c.Series.ToLowerInvariant().Contains(s) ||
                c.Color.ToLowerInvariant().Contains(s) ||
                c.SellerName.ToLowerInvariant().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(category) && category != "All")
        {
            query = query.Where(c => c.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        return query.OrderBy(c => c.Id).ToList();
    }

    public HotWheelCar AddCar(HotWheelCar car)
    {
        lock (_cars)
        {
            car.Id = ++_nextId;
            car.IsUserUploaded = true;
            _cars.Add(car);
        }
        return car;
    }

    public OrderModel PlaceOrder(OrderModel order)
    {
        _orders.Add(order);
        foreach (var item in order.Items)
        {
            var car = GetCarById(item.CarId);
            if (car != null && car.Stock > 0)
            {
                car.Stock = Math.Max(0, car.Stock - item.Quantity);
            }
        }
        return order;
    }

    private void SeedCars()
    {
        _cars.Clear();
        _cars.AddRange(new List<HotWheelCar>
        {
            new()
            {
                Id = 1,
                Name = "'94 Audi Avant RS2",
                Series = "HW Wagons (8/10)",
                Category = "Mainline",
                Year = 2024,
                Price = 12.00m,
                Condition = "Carded Mint",
                Scale = "1:64",
                Color = "Nardo Grey",
                Stock = 1,
                ImageUrl = "/img/cars/audi-avant-rs2.jpg",
                Description = "Collector #175/250 in HW Wagons series. Pristine blister card packaging.",
                SellerName = "zone"
            },
            new()
            {
                Id = 2,
                Name = "Toyota AE86 Sprinter Trueno",
                Series = "HW J-Imports (9/10)",
                Category = "Mainline",
                Year = 2024,
                Price = 15.00m,
                Condition = "Carded Mint",
                Scale = "1:64",
                Color = "Purple Graphic / Gold Rims",
                Stock = 1,
                ImageUrl = "/img/cars/toyota-ae86-trueno.jpg",
                Description = "Collector #198/250 in HW J-Imports series. Pop-up headlights, Japanese racing livery.",
                SellerName = "zone"
            },
            new()
            {
                Id = 3,
                Name = "2024 Aston Martin Vantage GT3",
                Series = "HW Exotics (9/10)",
                Category = "Mainline",
                Year = 2026,
                Price = 14.00m,
                Condition = "Carded Mint",
                Scale = "1:64",
                Color = "White with Lime Racing Stripes",
                Stock = 1,
                ImageUrl = "/img/cars/aston-martin-vantage-gt3.jpg",
                Description = "Collector #125/250 in HW Exotics series. High-downforce GT3 aero package with rear wing.",
                SellerName = "zone"
            }
        });
    }
}
