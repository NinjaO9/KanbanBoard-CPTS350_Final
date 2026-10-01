using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PropertyChangedEventsDemo.Models;

public partial class Person : INotifyPropertyChanged
{
    private string _firstName;
    private string _lastName;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string FirstName
    {
        get => this._firstName;
        set => this.SetField(ref this._firstName, value);
    }

    public string LastName
    {
        get => this._lastName;
        set => this.SetField(ref this._lastName, value);
    }

    /// <inheritdoc/>

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Special SetField function to share custom set functionality on properties and trigger observers.
    /// </summary>
    /// <param name="field">Field being changed.</param>
    /// <param name="value">Value to be set for the change.</param>
    /// <param name="propertyName">Name of the property being changed.</param>
    /// <typeparam name="T">Type of field/value (must match).</typeparam>
    /// <returns>Success if a change happened.</returns>
    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        this.OnPropertyChanged(propertyName);
        return true;
    }
}