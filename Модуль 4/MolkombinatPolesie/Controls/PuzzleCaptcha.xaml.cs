using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MolkombinatPolesie.Controls;

public partial class PuzzleCaptcha : UserControl
{
    private const int PieceCount = 4;

    // какой фрагмент стоит на каждом месте
    private readonly int[] _order = { 0, 1, 2, 3 };
    private readonly Button[] _buttons = new Button[PieceCount];
    private int _selectedPlace = -1;

    public PuzzleCaptcha()
    {
        InitializeComponent();
        CreateButtons();
        Shuffle();
    }

    // пазл собран, если каждый фрагмент на своем месте
    public bool IsSolved
    {
        get
        {
            for (int place = 0; place < PieceCount; place++)
            {
                if (_order[place] != place)
                {
                    return false;
                }
            }

            return true;
        }
    }

    public void Shuffle()
    {
        // мешаем, пока картинка не станет неправильной
        do
        {
            Random.Shared.Shuffle(_order);
        }
        while (IsSolved);

        _selectedPlace = -1;
        ShowPieces();
    }

    private void CreateButtons()
    {
        for (int place = 0; place < PieceCount; place++)
        {
            var button = new Button();
            button.Tag = place;
            button.Background = Brushes.White;
            button.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            button.VerticalContentAlignment = VerticalAlignment.Stretch;
            button.Click += PieceButton_Click;
            AutomationProperties.SetName(button, "Место " + (place + 1));
            _buttons[place] = button;
            PiecesGrid.Children.Add(button);
        }
    }

    private void ShowPieces()
    {
        for (int place = 0; place < PieceCount; place++)
        {
            var uri = new Uri($"pack://application:,,,/Images/{_order[place] + 1}.png");
            _buttons[place].Content = new Image { Source = new BitmapImage(uri), Stretch = Stretch.Fill };

            bool isSelected = place == _selectedPlace;
            _buttons[place].BorderBrush = isSelected ? Brushes.OrangeRed : Brushes.LightGray;
            _buttons[place].BorderThickness = new Thickness(isSelected ? 3 : 1);
        }
    }

    private void PieceButton_Click(object sender, RoutedEventArgs e)
    {
        int place = (int)((Button)sender).Tag;

        if (_selectedPlace == -1)
        {
            _selectedPlace = place;
        }
        else
        {
            // меняем местами два выбранных фрагмента
            (_order[place], _order[_selectedPlace]) = (_order[_selectedPlace], _order[place]);
            _selectedPlace = -1;
        }

        ShowPieces();
    }

    private void ShuffleButton_Click(object sender, RoutedEventArgs e)
    {
        Shuffle();
    }
}
