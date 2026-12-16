using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using ChudoObuv.Data;
using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv;

public partial class CatalogWindow : Window
{
    private List<CatalogItem> products = new();
    private readonly bool isPicker;
    private bool isReady;

    public CatalogWindow() : this(false)
    {
    }

    public CatalogWindow(bool isPicker)
    {
        this.isPicker = isPicker;
        InitializeComponent();
        SortBox.ItemsSource = new[] { "Без сортировки", "Цена по возрастанию", "Цена по убыванию" };
        SortBox.SelectedIndex = 0;
        Loaded += (_, _) => Refresh();
    }

    private void Refresh()
    {
        isReady = false;
        bool isUser = Session.User != null;
        UserText.Text = Session.User?.Name ?? "";
        LoginButton.Content = isUser ? "Выйти" : "Войти";
        LoginButton.Visibility = isPicker ? Visibility.Collapsed : Visibility.Visible;
        BackButton.Visibility = isPicker ? Visibility.Visible : Visibility.Collapsed;
        Tools.Visibility = isUser ? Visibility.Visible : Visibility.Collapsed;
        CartButton.Visibility = Tools.Visibility;
        OrdersButton.Visibility = Session.IsStaff && !isPicker ? Visibility.Visible : Visibility.Collapsed;
        string selected = CategoryBox.SelectedItem as string ?? "Все категории";
        using var db = new ChudoObuvContext();
        var categories = db.Categories.OrderBy(c => c.Name).Select(c => c.Name).ToList().Prepend("Все категории").ToList();
        CategoryBox.ItemsSource = categories;
        CategoryBox.SelectedItem = selected;
        products = Db.Products();
        isReady = true;
        Show_Products();
    }

    private void Show_Products()
    {
        IEnumerable<CatalogItem> result = products;
        if (Session.User != null)
        {
            string text = SearchBox.Text.Trim();
            result = result.Where(p => p.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase) || p.Description.Contains(text, StringComparison.CurrentCultureIgnoreCase));
            if (CategoryBox.SelectedIndex > 0)
            {
                result = result.Where(p => p.Category == (string)CategoryBox.SelectedItem);
            }
            if (SortBox.SelectedIndex == 1)
            {
                result = result.OrderBy(p => p.FinalPrice);
            }
            if (SortBox.SelectedIndex == 2)
            {
                result = result.OrderByDescending(p => p.FinalPrice);
            }
        }
        ProductList.ItemsSource = result.ToList();
    }

    private void Filter_Changed(object sender, EventArgs e)
    {
        if (isReady)
        {
            Show_Products();
        }
    }

    private void Product_ButtonClick(object sender, MouseButtonEventArgs e)
    {
        if (Session.User == null)
        {
            Message.Info("Для оформления заказа войдите в систему: нажмите «Войти» и введите логин.");
            return;
        }
        var product = (CatalogItem)((FrameworkElement)sender).DataContext;
        new ProductWindow(product) { Owner = this }.ShowDialog();
        Refresh();
    }

    private void Login_ButttonClick(object sender, RoutedEventArgs e)
    {
        if (Session.User == null)
        {
            new LoginWindow { Owner = this }.ShowDialog();
        }
        else if (Session.Cart.Count == 0 || Message.Confirm("Неподтверждённый заказ будет удалён. Выйти?"))
        {
            Session.User = null;
            Session.Cart.Clear();
        }
        Refresh();
    }

    private void Cart_ButtonClick(object sender, RoutedEventArgs e)
    {
        new CartWindow { Owner = this }.ShowDialog();
        Refresh();
    }

    private void Orders_ButtonClick(object sender, RoutedEventArgs e)
    {
        new OrdersWindow { Owner = this }.ShowDialog();
        Refresh();
    }

    private void Back_ButtonClick(object sender, RoutedEventArgs e) => Close();
}
