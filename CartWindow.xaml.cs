using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using ChudoObuv.Data;
using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv;

public partial class CartWindow : Window
{
    private record Client(int Id, string Name);

    public CartWindow()
    {
        InitializeComponent();
        using var db = new ChudoObuvContext();
        var clients = db.Appusers.OrderBy(u => u.Lastname).ToList().Select(u => new Client(u.Id, Db.FullName(u))).ToList();
        ClientBox.ItemsSource = clients;
        ClientBox.SelectedItem = clients.First(c => c.Id == Session.User!.Id);
        ClientBox.Visibility = Session.IsStaff ? Visibility.Visible : Visibility.Collapsed;
        Refresh();
    }

    private void Refresh()
    {
        Lines.ItemsSource = Session.Cart.ToList();
        TotalText.Text = $"Итого: {Session.Cart.Sum(l => l.Sum):N2} ₽";
    }

    private void Remove_ButtonClick(object sender, RoutedEventArgs e)
    {
        if (Lines.SelectedItem is not OrderLine line)
        {
            Message.Error("Выберите позицию в таблице.");
            return;
        }
        if (Message.Confirm("Удалить позицию из заказа?"))
        {
            Session.Cart.Remove(line);
            Refresh();
        }
    }

    private void Cancel_ButtonClick(object sender, RoutedEventArgs e)
    {
        if (Message.Confirm("Отказаться от заказа? Все позиции будут удалены."))
        {
            Session.Cart.Clear();
            Close();
        }
    }

    private void Confirm_ButtonClick(object sender, RoutedEventArgs e)
    {
        if (Session.Cart.Count == 0)
        {
            Message.Error("Заказ пуст. Добавьте товары из каталога.");
            return;
        }
        if (!Message.Confirm("Оформить заказ?"))
        {
            return;
        }
        try
        {
            Db.CreateOrder(((Client)ClientBox.SelectedItem).Id, Session.Cart);
        }
        catch (InvalidOperationException ex)
        {
            Message.Error(ex.Message);
            return;
        }
        Session.Cart.Clear();
        Message.Info("Заказ оформлен.");
        Close();
    }

    private void Back_ButtonClick(object sender, RoutedEventArgs e) => Close();
}
