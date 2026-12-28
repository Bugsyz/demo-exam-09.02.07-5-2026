using System.IO;
using System.Windows;
using MolkombinatPolesieValidator.Services;

namespace MolkombinatPolesieValidator.Views;

public partial class ValidationWindow : Window
{
    private readonly FullNameClient _client = new();
    private readonly FullNameValidator _validator = new();
    private readonly TestCaseDocument _document = new();

    public ValidationWindow()
    {
        InitializeComponent();
    }

    private async void GetDataButton_Click(object sender, RoutedEventArgs e)
    {
        GetDataButton.IsEnabled = false;

        try
        {
            FullNameText.Text = await _client.GetFullNameAsync();
            ResultText.Text = "";
        }
        catch (Exception exception)
        {
            MessageBox.Show("Не удалось получить данные. Проверьте, что эмулятор TransferSimulator запущен.\n\n"
                + exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        GetDataButton.IsEnabled = true;
    }

    private void SendResultButton_Click(object sender, RoutedEventArgs e)
    {
        string fullName = FullNameText.Text;

        if (fullName == "")
        {
            MessageBox.Show("Сначала нажмите \"Получить данные\"", "Предупреждение",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        bool hasSymbols = _validator.HasSpecialSymbols(fullName);
        bool hasDigits = _validator.HasDigits(fullName);

        try
        {
            _document.WriteResults(!hasSymbols, !hasDigits);
        }
        catch (IOException)
        {
            // word блокирует открытый файл
            MessageBox.Show("Не удалось записать результат. Закройте файл ТестКейс.docx и повторите.", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        ResultText.Text = hasSymbols || hasDigits
            ? "ФИО содержит запрещенные символы"
            : "ФИО не содержит запрещенных символов";
    }
}
