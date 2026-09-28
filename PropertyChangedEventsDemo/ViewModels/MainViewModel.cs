using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PropertyChangedEventsDemo.Models;

namespace PropertyChangedEventsDemo.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private Person _dummy = new Person();

    private readonly string _windowTitlePrefix = "Cpts 321: Property Changed Events Demo";

    public MainViewModel()
    {
        this._dummy.PropertyChanged += this.Person_PropertyChanged;
        this.WindowTitle = this._windowTitlePrefix;
    }

    private void Person_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(this._dummy.FirstName))
        {
            this.FirstName = this._dummy.FirstName;
        }
        else if (e.PropertyName == nameof(this._dummy.LastName))
        {
            this.LastName = this._dummy.LastName;
        }

        this.WindowTitle = $"{this._windowTitlePrefix} - {this._dummy.FirstName} {this._dummy.LastName}";
    }

    [ObservableProperty]
    public partial string WindowTitle { get; set; }

    [ObservableProperty]
    public partial string FirstName { get; set; }

    [ObservableProperty]
    public partial string LastName { get; set; }


    /// <summary>
    /// Button action on first name.
    /// </summary>
    /// <param name="newFirstName">new first name.</param>
    public void ButtonFirstNameOnCLickCommand(string newFirstName)
    {
        this._dummy.FirstName = newFirstName;
        this.FirstName = this._dummy.FirstName;
    }

    /// <summary>
    /// Button action on last name
    /// </summary>
    /// <param name="newLastName">new last name.</param>
    public void ButtonLastNameOnCLickCommand(string newLastName)
    {
        this._dummy.LastName = newLastName;
        this.LastName = this._dummy.LastName;
    }
}