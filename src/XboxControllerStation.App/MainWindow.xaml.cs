using System.Windows;
using XboxControllerStation.Core.ViewModels;

namespace XboxControllerStation.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel(
            App.Controllers,
            App.Mapper,
            App.Toggle,
            new SettingsViewModel(App.Settings, App.Localization),
            action => Dispatcher.BeginInvoke(action));
    }
}
