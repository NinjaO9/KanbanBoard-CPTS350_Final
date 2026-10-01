namespace PropertyChangedEventsDemo.ViewModels;

using System.ComponentModel;
using PropertyChangedEventsDemo.Models;
using CommunityToolkit.Mvvm.ComponentModel;

/// <summary>
/// MainViewModel partial class; handles the view that the user sees.
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    /// <summary>
    /// Hardcoded prefix for window title.
    /// </summary>
    private const string WindowTitlePrefix = "Cpts 321: Property Changed Events Demo";

    /// <summary>
    /// Dummy person obj. to contain active person.
    /// </summary>
    [ObservableProperty]
    private Person _dummy = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="MainViewModel"/> class.
    /// Basic constructor for MainViewModel to initialize variables/properties.
    /// </summary>
    public MainViewModel()
    {
        this.Dummy.PropertyChanged += this.Person_PropertyChanged;
        this.WindowTitle = WindowTitlePrefix;
    }

    [ObservableProperty]
    public partial string WindowTitle { get; set; }

    /// <summary>
    /// Button action on first name.
    /// </summary>
    /// <param name="newFirstName">new first name.</param>
    public void ButtonFirstNameOnCLickCommand(string newFirstName)
    {
        this.Dummy.FirstName = newFirstName;
    }

    /// <summary>
    /// Button action on last name
    /// </summary>
    /// <param name="newLastName">new last name.</param>
    public void ButtonLastNameOnCLickCommand(string newLastName)
    {
        this.Dummy.LastName = newLastName;
    }

    private void Person_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        this.WindowTitle = $"{WindowTitlePrefix} - {this.Dummy.FirstName} {this.Dummy.LastName}";
    }
}