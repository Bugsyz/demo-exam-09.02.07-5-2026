using System.Windows;
using System.Windows.Threading;
using Microsoft.Data.SqlClient;

namespace MolkombinatPolesie;

public partial class App : Application
{
    // ловим все ошибки, чтобы приложение не вылетало
    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        string text = "Произошла непредвиденная ошибка. Повторите действие.\n\n" + e.Exception.Message;

        if (e.Exception is SqlException)
        {
            text = "Ошибка при работе с базой данных. Проверьте, что сервер запущен и база создана.\n\n" + e.Exception.Message;
        }

        MessageBox.Show(text, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
