using System.Globalization;
using System.Threading;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Themes.Fluent;

namespace StudentManagement.Desktop;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // Force Gregorian dates regardless of the Mac regional calendar (e.g. Hijri in Saudi settings).
        var culture=(CultureInfo)CultureInfo.GetCultureInfo("en-GB").Clone();
        culture.DateTimeFormat.Calendar=new GregorianCalendar();
        CultureInfo.DefaultThreadCurrentCulture=culture;
        CultureInfo.DefaultThreadCurrentUICulture=culture;
        Thread.CurrentThread.CurrentCulture=culture;
        Thread.CurrentThread.CurrentUICulture=culture;

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UsePlatformDetect().LogToTrace();
}

public sealed class App : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        Styles.Add(new StyleInclude(new Uri("avares://StudentManagement/"))
        {
            Source = new Uri("avares://Avalonia.Controls.DataGrid/Themes/Fluent.xaml")
        });
        RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light;
    }

    public override void OnFrameworkInitializationCompleted()
    {
        AppSettingsManager.Load();
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new LoginWindow();
        base.OnFrameworkInitializationCompleted();
    }
}
