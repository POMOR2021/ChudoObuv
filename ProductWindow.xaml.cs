using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using ChudoObuv.Data;
using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv;

public partial class ProductWindow : Window
{
    private record SizeItem(int Id, decimal Size, int Available)
    {
        public string Text => $"{Size} (доступно {Available})";
    }

    private readonly CatalogItem product;

    public ProductWindow(CatalogItem product)
    {
        this.product = product;
        InitializeComponent();
        DataContext = product;
        using var db = new ChudoObuvContext();
        var sizes = db.Productsizes.Where(s => s.Productid == product.Id).OrderBy(s => s.Sizevalue).Select(s => new SizeItem(s.Id, s.Sizevalue, s.Quantity)).ToList();
        RangeText.Text = "Размерный ряд: " + string.Join(", ", sizes.Select(s => s.Size));
        SizeBox.ItemsSource = sizes.Where(s => s.Available > 0).ToList();
    }

    private void Quantity_Input(object sender, TextCompositionEventArgs e)
    {
        if (!e.Text.All(char.IsAsciiDigit))
        {
            e.Handled = true;
            Message.Error("В поле «Количество пар» можно вводить только цифры.");
        }
    }

    private void Add_ButtonClick(object sender, RoutedEventArgs e)
    {
        if (SizeBox.SelectedItem is not SizeItem size)
        {
            Message.Error("Выберите размер из списка доступных.");
            return;
        }
        int index = Session.Cart.FindIndex(l => l.ProductSizeId == size.Id);
        int inCart = index < 0 ? 0 : Session.Cart[index].Quantity;
        if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity < 1 || quantity + inCart > size.Available)
        {
            Message.Error($"Введите количество от 1 до {size.Available - inCart} (в заказе уже {inCart}).");
            return;
        }
        var line = new OrderLine(size.Id, product.Header, size.Size, quantity + inCart, product.FinalPrice);
        if (index < 0)
        {
            Session.Cart.Add(line);
        }
        else
        {
            Session.Cart[index] = line;
        }
        Message.Info("Товар добавлен в заказ.");
        Close();
    }

    private void Back_ButtonClick(object sender, RoutedEventArgs e) => Close();
}
