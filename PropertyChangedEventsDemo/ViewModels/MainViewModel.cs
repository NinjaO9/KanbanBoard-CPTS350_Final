using CommunityToolkit.Mvvm.ComponentModel;
using PropertyChangedEventsDemo.Models;

namespace PropertyChangedEventsDemo.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    private Person _dummy = new Person();

    public void changeFirstName(string name)
    {
        _dummy.FirstName = name;
    }

    public void changeLastName(string name)
    {
        _dummy.LastName = name;
    }
}