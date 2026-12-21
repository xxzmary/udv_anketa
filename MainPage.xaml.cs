namespace BookClub;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        // После очистки две подсказки могут иметь одинаковую высоту, но высота формы меняется.
        _form_.SizeChanged += (_, _) =>
        {
            if (_result_.IsVisible)
                Dispatcher.Dispatch(ScrollToResult);
        };
    }

    async void ScrollToResult() => await _scroll_.ScrollToAsync(0, _form_.Height, true);

    static string Answer(bool value) => value ? "да" : "нет";

    void ShowResult(object sender, EventArgs e)
    {
        string name = _name_.Text?.Trim() ?? "";
        string email = _email_.Text?.Trim() ?? "";
        string book = _book_.Text?.Trim() ?? "";
        bool wasVisible = _result_.IsVisible;
        if (name == "" || !System.Net.Mail.MailAddress.TryCreate(email, out _) || _genre_.SelectedIndex < 0)
            _result_.Text = "Укажите имя, корректную почту и жанр.";
        else if (_suggest_.IsToggled && book == "")
            _result_.Text = "Напишите название книги или выключите предложение.";
        else if (_date_.Date > DateTime.Today)
            _result_.Text = "Дата начала чтения не может быть в будущем.";
        else
        {
            var format = _paper_.IsChecked ? _paper_.Value : _digital_.IsChecked ? _digital_.Value : _audio_.Value;
            _result_.Text = $"{name}, {email}\nЖанр: {_genre_.SelectedItem}\nФормат: {format}\n" +
                $"Чат: {Answer(_chat_.IsChecked)}\nПодборки: {Answer(_news_.IsChecked)}\n" +
                $"Предложение: {(_suggest_.IsToggled ? book : "нет")}\n" +
                $"Начало чтения: {_date_.Date:dd.MM.yyyy}\nКниг в месяц: {_count_.Value}";
        }
        _result_.IsVisible = true;
        if (wasVisible)
            ScrollToResult();
    }

    async void ClearForm(object sender, EventArgs e)
    {
        _name_.Text = _email_.Text = _book_.Text = _result_.Text = "";
        _genre_.SelectedIndex = -1;
        _paper_.IsChecked = true;
        _chat_.IsChecked = _news_.IsChecked = _suggest_.IsToggled = false;
        _date_.Date = new DateTime(2026, 9, 1);
        _count_.Value = 2;
        _result_.IsVisible = false;
        await _scroll_.ScrollToAsync(0, 0, true);
    }
}
