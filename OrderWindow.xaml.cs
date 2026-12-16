using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using ChudoObuv.Data;
using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv;

public partial class OrderWindow : Window
{
    private readonly int orderId;

    public OrderWindow(int orderId, DateOnly date)
    {
        this.orderId = orderId;
        InitializeComponent();
        DateBox.SelectedDate = date.ToDateTime(TimeOnly.MinValue);
        DateBox.DisplayDateEnd = DateTime.Today;
        AdminPanel.Visibility = Session.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        Refresh();
    }

    private void Refresh()
    {
        using var db = new ChudoObuvContext();
        var lines = db.Orderitems.Where(i => i.Orderid == orderId)
            .Select(i => new OrderLine(i.Productsizeid, i.Productsize.Product.Manufacturer.Name + " | " + i.Productsize.Product.Name, i.Productsize.Sizevalue, i.Quantity, i.Price, i.Id))
            .ToList();
        Lines.ItemsSource = lines;
        TotalText.Text = $"Итого: {lines.Sum(l => l.Sum):N2} ₽";
    }

    private void Save_ButtonClick(object sender, RoutedEventArgs e)
    {
        if (DateBox.SelectedDate is not DateTime date || date > DateTime.Today)
        {
            Message.Error("Укажите корректную дату не позже сегодняшней в формате дд.мм.гггг.");
            return;
        }
        using var db = new ChudoObuvContext();
        db.Orders.Single(o => o.Id == orderId).Orderdate = DateOnly.FromDateTime(date);
        db.SaveChanges();
        Message.Info("Дата заказа изменена.");
    }

    private void Remove_ButtonClick(object sender, RoutedEventArgs e)
    {
        if (Lines.SelectedItem is not OrderLine line)
        {
            Message.Error("Выберите позицию в таблице.");
            return;
        }
        if (Message.Confirm("Удалить товарную позицию из заказа? Это действие необратимо."))
        {
            Db.DeleteItem(line.ItemId);
            Refresh();
        }
    }

    private void Back_ButtonClick(object sender, RoutedEventArgs e) => Close();
}
