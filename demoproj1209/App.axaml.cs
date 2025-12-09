using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using demoproj1209.Model;
using demoproj1209.ViewModels;
using demoproj1209.Views;

namespace demoproj1209;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Line below is needed to remove Avalonia data validation.
        // Without this line you will get duplicate validations from both Avalonia and CT
        BindingPlugins.DataValidators.RemoveAt(0);


        TextDataAccess acc = new TextDataAccess();
        MainModel model = new MainModel(acc);
        MainViewModel viewModel = new MainViewModel(model);

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = viewModel
            };
            viewModel.ChangeView += (s, e) =>
            {
                desktop.MainWindow.Content = new PeoplePanel
                {
                    DataContext = e.Person
                };
            };
            viewModel.GoBack += (s, e) =>
            {
                desktop.MainWindow.Content = new MainView
                {
                    DataContext = viewModel
                };
            };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainView
            {
                DataContext = viewModel
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
