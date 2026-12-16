using System.IO;
using System.Windows;
using ChudoObuv.Data;
using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv;

public record User(int Id, string Name, string Role);

public record OrderLine(int ProductSizeId, string Name, decimal Size, int Quantity, decimal Price, int ItemId = 0)
{
    public decimal Sum => Price * Quantity;
}

public class CatalogItem
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Maker { get; init; } = "";
    public string Category { get; init; } = "";
    public string Composition { get; init; } = "";
    public string Description { get; init; } = "";
    public string Image { get; init; } = "";
    public decimal Price { get; init; }
    public int Total { get; init; }
    public bool HasRecentOrders { get; init; }
    public string Header => $"{Maker} | {Name}";
    public string Amount => Total > 5 ? "много" : "мало";
    public bool IsLow => Total <= 3;
    public decimal FinalPrice => HasRecentOrders ? Price : Math.Round(Price * 0.75m, 2);
    public string ImagePath
    {
        get
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Images", Image);
            return File.Exists(path) ? path : Path.Combine(AppContext.BaseDirectory, "Resources", "picture.png");
        }
    }
}

public static class Session
{
    public static User? User;
    public static readonly List<OrderLine> Cart = new();
    public static bool IsStaff => User?.Role is "Администратор" or "Менеджер";
    public static bool IsAdmin => User?.Role == "Администратор";
}

public static class Db
{
    public static string FullName(Appuser user) => string.Join(" ", new[] { user.Lastname, user.Firstname, user.Middlename }.Where(x => !string.IsNullOrEmpty(x)));

    public static List<CatalogItem> Products()
    {
        var end = new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 1);
        var start = end.AddMonths(-1);
        using var db = new ChudoObuvContext();
        return db.Products.Select(p => new CatalogItem
        {
            Id = p.Id,
            Name = p.Name,
            Maker = p.Manufacturer.Name,
            Category = p.Subcategory.Category.Name,
            Composition = p.Composition,
            Description = p.Description,
            Image = p.Image ?? "",
            Price = p.Price,
            Total = p.Productsizes.Sum(s => s.Quantity),
            HasRecentOrders = p.Productsizes.Any(s => s.Orderitems.Any(i => i.Order.Orderdate >= start && i.Order.Orderdate < end))
        }).ToList();
    }

    public static void CreateOrder(int userId, IEnumerable<OrderLine> lines)
    {
        using var db = new ChudoObuvContext();
        using var transaction = db.Database.BeginTransaction();
        var order = new Order { Userid = userId, Orderdate = DateOnly.FromDateTime(DateTime.Today) };
        foreach (var line in lines)
        {
            int updated = db.Productsizes
                .Where(s => s.Id == line.ProductSizeId && s.Quantity >= line.Quantity)
                .ExecuteUpdate(x => x.SetProperty(s => s.Quantity, s => s.Quantity - line.Quantity));
            if (updated == 0)
            {
                throw new InvalidOperationException($"Недостаточно товара: {line.Name}, размер {line.Size}. Удалите позицию и добавьте меньшее количество.");
            }
            order.Orderitems.Add(new Orderitem { Productsizeid = line.ProductSizeId, Quantity = line.Quantity, Price = line.Price });
        }
        db.Orders.Add(order);
        db.SaveChanges();
        transaction.Commit();
    }

    public static void DeleteOrder(int orderId)
    {
        using var db = new ChudoObuvContext();
        var order = db.Orders.Include(o => o.Orderitems).ThenInclude(i => i.Productsize).Single(o => o.Id == orderId);
        foreach (var item in order.Orderitems)
        {
            item.Productsize.Quantity += item.Quantity;
        }
        db.Orderitems.RemoveRange(order.Orderitems);
        db.Orders.Remove(order);
        db.SaveChanges();
    }

    public static void DeleteItem(int itemId)
    {
        using var db = new ChudoObuvContext();
        var item = db.Orderitems.Include(i => i.Productsize).Single(i => i.Id == itemId);
        item.Productsize.Quantity += item.Quantity;
        db.Orderitems.Remove(item);
        db.SaveChanges();
    }
}

public static class Message
{
    public static void Error(string text) => MessageBox.Show(text, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
    public static void Info(string text) => MessageBox.Show(text, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
    public static bool Confirm(string text) => MessageBox.Show(text, "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;
}
