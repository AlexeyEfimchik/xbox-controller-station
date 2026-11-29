using XboxControllerStation.Core.ViewModels;

namespace XboxControllerStation.Core.Tests.ViewModels;

public class RelayCommandTests
{
    [Fact]
    public void Execute_RunsAction()
    {
        var runs = 0;
        var command = new RelayCommand(() => runs++);

        command.Execute(null);

        Assert.Equal(1, runs);
    }

    [Fact]
    public void CanExecute_IsTrue()
    {
        Assert.True(new RelayCommand(() => { }).CanExecute(null));
    }
}
