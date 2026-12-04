using LanguageTreeApp.Pages;
using LanguageTreeApp.Services;


namespace LanguageTreeApp;

public sealed partial class AppShell : Shell
{
    public AppShell()
    {
        Routing.RegisterRoute("details", typeof(DetailPage));

        Items.Add(new ShellContent
        {
            Title = "Главная",
            Route = "home",
            ContentTemplate = new DataTemplate(typeof(HomePage))
        });

        FlyoutBehavior = FlyoutBehavior.Disabled;
    }
}