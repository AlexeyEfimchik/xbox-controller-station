using System.ComponentModel;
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

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        if (App.IsExiting)
        {
            return;
        }

        e.Cancel = true;
        switch (CloseDialog.Ask(this))
        {
            case CloseChoice.Minimize:
                Hide();
                break;
            case CloseChoice.Exit:
                // Shutdown closes this window, which is not allowed while its Closing event is still running.
                Dispatcher.BeginInvoke(((App)Application.Current).ExitApplication);
                break;
        }
    }
}
