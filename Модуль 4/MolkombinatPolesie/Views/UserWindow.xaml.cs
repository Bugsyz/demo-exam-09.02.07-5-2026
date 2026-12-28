using System.Windows;
using MolkombinatPolesie.Models;

namespace MolkombinatPolesie.Views;

public partial class UserWindow : Window
{
    public UserWindow(User user)
    {
        InitializeComponent();
        WelcomeText.Text = "Добро пожаловать, " + user.Login + "!";
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        new LoginWindow().Show();
        Close();
    }
}
