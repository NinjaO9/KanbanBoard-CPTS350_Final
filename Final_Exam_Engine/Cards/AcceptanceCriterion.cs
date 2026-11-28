// <copyright file="AcceptanceCriterion.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Final_Exam_Engine.Cards;

/// <summary>
/// One acceptance criterion on a feature card.
/// </summary>
public class AcceptanceCriterion : INotifyPropertyChanged
{
    /// <summary>
    /// Check if the acceptance criterion is completed.
    /// </summary>
    private bool _isChecked;

    /// <summary>
    /// Initializes a new instance of the <see cref="AcceptanceCriterion"/> class.
    /// </summary>
    /// <param name="text">Text label of the criteria.</param>
    public AcceptanceCriterion(string text)
    {
        this.Text = text;
    }

    /// <summary>
    /// Alerts when the criteria gets updated.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Gets the label of the criteria.
    /// </summary>
    public string Text { get; private set; }

    /// <summary>
    /// Gets or sets a value indicating whether check for if the criterion has been completed.
    /// </summary>
    public bool IsChecked
    {
        get => this._isChecked;
        set => this.SetField(ref this._isChecked, value);
    }

    /// <summary>
    /// Operation to handle when a property is changed.
    /// </summary>
    /// <param name="propertyName">Name of the property changed.</param>
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Middle man method for method changing.
    /// </summary>
    /// <param name="field">Field to modify.</param>
    /// <param name="value">Value of the field.</param>
    /// <param name="propertyName">Name of the property.</param>
    /// <typeparam name="T">Type of the field being changed.</typeparam>
    /// <returns>Success factor.</returns>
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
