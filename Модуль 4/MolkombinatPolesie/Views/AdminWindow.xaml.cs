using System.Windows;
using MolkombinatPolesie.Data;
using MolkombinatPolesie.Models;

namespace MolkombinatPolesie.Views;

public partial class AdminWindow : Window
{
    private readonly UserRepository _users = new();
    private readonly User _currentUser;

    public AdminWindow(User currentUser)
    {
        InitializeComponent();
        _currentUser = currentUser;
        LoadUsers();
    }

    private void LoadUsers()
    {
        UsersGrid.ItemsSource = _users.GetAll();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        OpenEditWindow(null);
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        User? user = GetSelectedUser();

        if (user != null)
        {
            OpenEditWindow(user);
        }
    }

    private void UnblockButton_Click(object sender, RoutedEventArgs e)
    {
        User? user = GetSelectedUser();

        if (user == null)
        {
            return;
        }

        if (!user.IsBlocked)
        {
            MessageBox.Show("Этот пользователь не заблокирован", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        user.IsBlocked = false;
        _users.Update(user, "");
        LoadUsers();
        MessageBox.Show("Блокировка снята", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        new LoginWindow().Show();
        Close();
    }

    private User? GetSelectedUser()
    {
        if (UsersGrid.SelectedItem is User user)
        {
            return user;
        }

        MessageBox.Show("Сначала выберите пользователя в таблице", "Предупреждение",
            MessageBoxButton.OK, MessageBoxImage.Warning);
        return null;
    }

    private void OpenEditWindow(User? user)
    {
        var window = new UserEditWindow(user, _currentUser.Id);
        window.Owner = this;

        if (window.ShowDialog() == true)
        {
            LoadUsers();
        }
    }
}
