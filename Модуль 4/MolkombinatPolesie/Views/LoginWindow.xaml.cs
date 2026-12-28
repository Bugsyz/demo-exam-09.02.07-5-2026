using System.Windows;
using MolkombinatPolesie.Data;
using MolkombinatPolesie.Models;

namespace MolkombinatPolesie.Views;

public partial class LoginWindow : Window
{
    private const string BlockedText = "Вы заблокированы. Обратитесь к администратору";
    private const string WrongPasswordText =
        "Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные";
    private const string WrongPuzzleText = "Пазл собран неверно. Соберите картинку и попробуйте ещё раз";

    private readonly UserRepository _users = new();

    public LoginWindow()
    {
        InitializeComponent();
        LoginTextBox.Focus();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginTextBox.Text.Trim();
        string password = UserPasswordBox.Password;

        if (login == "" || password == "")
        {
            MessageBox.Show("Заполните поля \"Логин\" и \"Пароль\"", "Предупреждение",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        User? user = _users.FindByLogin(login);

        if (user != null && user.IsBlocked)
        {
            ShowError(BlockedText);
            return;
        }

        if (!Captcha.IsSolved)
        {
            RegisterFail(user, WrongPuzzleText);
            return;
        }

        if (user == null || !_users.CheckPassword(user.Id, password))
        {
            RegisterFail(user, WrongPasswordText);
            return;
        }

        _users.ResetFailedAttempts(user.Id);
        MessageBox.Show("Вы успешно авторизовались", "Информация",
            MessageBoxButton.OK, MessageBoxImage.Information);
        OpenDesktop(user);
    }

    // считаем ошибку и мешаем пазл заново
    private void RegisterFail(User? user, string message)
    {
        if (user != null)
        {
            _users.AddFailedAttempt(user.Id);
        }

        Captcha.Shuffle();
        ShowError(message);
    }

    private void OpenDesktop(User user)
    {
        Window desktop = user.RoleName == Role.AdminName ? new AdminWindow(user) : new UserWindow(user);
        desktop.Show();
        Close();
    }

    private static void ShowError(string message)
    {
        MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
