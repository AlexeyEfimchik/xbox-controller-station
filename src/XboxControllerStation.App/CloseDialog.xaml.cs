using System.Windows;
using System.Windows.Input;

namespace XboxControllerStation.App;

public enum CloseChoice
{
    Cancel,
    Minimize,
    Exit,
}

public partial class CloseDialog : Window
{
    private CloseDialog()
    {
        InitializeComponent();
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape)
            {
                Close();
            }
        };
    }

    public CloseChoice Choice { get; private set; } = CloseChoice.Cancel;

    public static CloseChoice Ask(Window owner)
    {
        var dialog = new CloseDialog { Owner = owner };
        dialog.ShowDialog();
        return dialog.Choice;
    }

    private void OnMinimize(object sender, RoutedEventArgs e) => CloseWith(CloseChoice.Minimize);

    private void OnExit(object sender, RoutedEventArgs e) => CloseWith(CloseChoice.Exit);

    private void CloseWith(CloseChoice choice)
    {
        Choice = choice;
        Close();
    }
}
