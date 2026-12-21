namespace BookClub;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // В x86_64-эмуляторе Mono иногда передаёт Android int.MaxValue вместо нулевого минимума.
        var mapper = Microsoft.Maui.Handlers.ViewHandler.ViewMapper;
        mapper.AppendToMapping(nameof(IView.MinimumWidth), (handler, view) =>
        {
            if (handler.PlatformView is Android.Views.View native && native.MinimumWidth == int.MaxValue)
                native.SetMinimumWidth(0);
        });
        mapper.AppendToMapping(nameof(IView.MinimumHeight), (handler, view) =>
        {
            if (handler.PlatformView is Android.Views.View native && native.MinimumHeight == int.MaxValue)
                native.SetMinimumHeight(0);
        });

        return MauiApp.CreateBuilder().UseMauiApp<App>().Build();
    }
}

public class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState) => new(new MainPage());
}
