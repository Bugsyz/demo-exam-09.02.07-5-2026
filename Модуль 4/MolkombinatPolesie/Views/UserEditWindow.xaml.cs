using System.Windows;
using MolkombinatPolesie.Data;
using MolkombinatPolesie.Models;

namespace MolkombinatPolesie.Views;

public partial class UserEditWindow : Window
{
    private readonly UserRepository _users = new();
    private readonly User _user;

    // если user = null, то добавляем нового
    public UserEditWindow(User? user, int currentUserId)
    {
        InitializeComponent();
        RoleComboBox.ItemsSource = new RoleRepository().GetAll();
        _user = user ?? new User();

        if (user == null)
        {
            return;
        }

        Title = "Молочный комбинат Полесье - Изменение пользователя";
        HeaderTextBlock.Text = "Изменение пользователя";
        PasswordLabel.Content = "Новый пароль (пусто - не менять)";
        LoginTextBox.Text = user.Login;
        RoleComboBox.SelectedValue = user.RoleId;
        BlockedCheckBox.IsChecked = user.IsBlocked;

        // себя нельзя заблокировать или лишить прав
        bool isAnotherUser = user.Id != currentUserId;
        RoleComboBox.IsEnabled = isAnotherUser;
        BlockedCheckBox.IsEnabled = isAnotherUser;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginTextBox.Text.Trim();
        string password = UserPasswordBox.Password;
        bool isNew = _user.Id == 0;

        if (login == "" || RoleComboBox.SelectedValue == null)
        {
            ShowWarning("Заполните логин и выберите роль");
            return;
        }

        if (isNew && password == "")
        {
            ShowWarning("Введите пароль для нового пользователя");
            return;
        }

        User? sameLogin = _users.FindByLogin(login);

        if (sameLogin != null && sameLogin.Id != _user.Id)
        {
            ShowWarning("Пользователь с логином \"" + login + "\" уже существует. Введите другой логин");
            return;
        }

        _user.Login = login;
        _user.RoleId = (int)RoleComboBox.SelectedValue;
        _user.IsBlocked = BlockedCheckBox.IsChecked == true;

        if (isNew)
        {
            _users.Add(_user, password);
        }
        else
        {
            _users.Update(_user, password);
        }

        MessageBox.Show("Данные сохранены", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        DialogResult = true;
    }

    private static void ShowWarning(string message)
    {
        MessageBox.Show(message, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
