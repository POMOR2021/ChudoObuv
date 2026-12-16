using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using ChudoObuv.Data;
using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv;

public partial class OrdersWindow : Window
{
    private record OrderRow(int Id, DateOnly OrderDate, string Client);

    public OrdersWindow()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh()
    {
        using var db = new ChudoObuvContext();
        Orders.ItemsSource = db.Orders.Include(o => o.User).OrderByDescending(o => o.Orderdate).ToList()
            .Select(o => new OrderRow(o.Id, o.Orderdate, Db.FullName(o.User))).ToList();
    }

    private void Add_ButtonClick(object sender, RoutedEventArgs e)
    {
        new CatalogWindow(true) { Owner = this }.ShowDialog();
        Refresh();
    }

    private void Open_ButtonClick(object sender, RoutedEventArgs e)
    {
        if (Orders.SelectedItem is not OrderRow row)
        {
            Message.Error("Выберите заказ в списке.");
            return;
        }
        new OrderWindow(row.Id, row.OrderDate) { Owner = this }.ShowDialog();
        Refresh();
    }

    private void Delete_ButtonClick(object sender, RoutedEventArgs e)
    {
        if (Orders.SelectedItem is not OrderRow row)
        {
            Message.Error("Выберите заказ в списке.");
            return;
        }
        if (Message.Confirm("Удалить заказ? Это действие необратимо."))
        {
            Db.DeleteOrder(row.Id);
            Refresh();
        }
    }

    private void Back_ButtonClick(object sender, RoutedEventArgs e) => Close();
}
