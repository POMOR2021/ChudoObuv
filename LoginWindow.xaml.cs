using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using ChudoObuv.Data;
using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        LoginBox.Focus();
    }

    private void Enter_ButtonClick(object sender, RoutedEventArgs e)
    {
        using var db = new ChudoObuvContext();
        string login = LoginBox.Text.Trim();
        var user = db.Appusers.Include(u => u.Role).FirstOrDefault(u => u.Login == login);
        if (user == null)
        {
            Message.Error("Пользователь с таким логином не найден. Проверьте раскладку и введите логин из списка пользователей системы.");
            return;
        }
        Session.User = new User(user.Id, Db.FullName(user), user.Role.Name);
        Close();
    }

    private void Back_ButtonClick(object sender, RoutedEventArgs e) => Close();
}
