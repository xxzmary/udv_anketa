namespace BookClub;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        // После очистки две подсказки могут иметь одинаковую высоту, но высота формы меняется.
        FormLayout.SizeChanged += (_, _) =>
        {
            if (ResultLabel.IsVisible)
                Dispatcher.Dispatch(ScrollToResult);
        };
    }

    async void ScrollToResult() => await FormScroll.ScrollToAsync(0, FormLayout.Height, true);

    static string Answer(bool value) => value ? "да" : "нет";

    void ShowResult(object sender, EventArgs e)
    {
        string name = NameEntry.Text?.Trim() ?? "";
        string email = EmailEntry.Text?.Trim() ?? "";
        string book = BookEditor.Text?.Trim() ?? "";
        bool wasVisible = ResultLabel.IsVisible;
        if (name == "" || !System.Net.Mail.MailAddress.TryCreate(email, out _) || GenrePicker.SelectedIndex < 0)
            ResultLabel.Text = "Укажите имя, корректную почту и жанр.";
        else if (SuggestSwitch.IsToggled && book == "")
            ResultLabel.Text = "Напишите название книги или выключите предложение.";
        else if (StartDatePicker.Date > DateTime.Today)
            ResultLabel.Text = "Дата начала чтения не может быть в будущем.";
        else
        {
            var format = PaperRadio.IsChecked ? PaperRadio.Value : DigitalRadio.IsChecked ? DigitalRadio.Value : AudioRadio.Value;
            ResultLabel.Text = $"{name}, {email}\nЖанр: {GenrePicker.SelectedItem}\nФормат: {format}\n" +
                $"Чат: {Answer(ChatCheckBox.IsChecked)}\nПодборки: {Answer(NewsCheckBox.IsChecked)}\n" +
                $"Предложение: {(SuggestSwitch.IsToggled ? book : "нет")}\n" +
                $"Начало чтения: {StartDatePicker.Date:dd.MM.yyyy}\nКниг в месяц: {CountStepper.Value}";
        }
        ResultLabel.IsVisible = true;
        if (wasVisible)
            ScrollToResult();
    }

    async void ClearForm(object sender, EventArgs e)
    {
        NameEntry.Text = EmailEntry.Text = BookEditor.Text = ResultLabel.Text = "";
        GenrePicker.SelectedIndex = -1;
        PaperRadio.IsChecked = true;
        ChatCheckBox.IsChecked = NewsCheckBox.IsChecked = SuggestSwitch.IsToggled = false;
        StartDatePicker.Date = new DateTime(2026, 9, 1);
        CountStepper.Value = 2;
        ResultLabel.IsVisible = false;
        await FormScroll.ScrollToAsync(0, 0, true);
    }
}
