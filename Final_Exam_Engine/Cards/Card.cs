// <copyright file="Card.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.ComponentModel;
using System.Runtime.CompilerServices;
using CardEditData = Final_Exam_Engine.CardEditDetails.CardEditDetails;

namespace Final_Exam_Engine.Cards;

/// <summary>
/// Base card class for other cards to inherit from.
/// </summary>
public abstract class Card : INotifyPropertyChanged
{
    /// <summary>
    /// Dependencies of this card.
    /// </summary>
    private readonly List<Card> _dependencies = [];

    /// <summary>
    /// Field for the due date of the card.
    /// </summary>
    private DateTime? _dueDate;

    /// <summary>
    /// Field for the assignee of the card.
    /// </summary>
    private Member? _assignee;

    /// <summary>
    /// Field for the title of the card.
    /// </summary>
    private string _title;

    /// <summary>
    /// Field for the description of this card.
    /// </summary>
    private string _description;

    /// <summary>
    /// Field for the status of this card.
    /// </summary>
    private CardStatus? _status;

    /// <summary>
    /// Flag for if card is waiting for assignment.
    /// </summary>
    private bool _isWaiting;

    /// <summary>
    /// Initializes a new instance of the <see cref="Card"/> class.
    /// </summary>
    /// <param name="creator">The creator of this card.</param>
    /// <param name="title">The title of this card.</param>
    /// <param name="description">The description of this card.</param>
    protected Card(Member creator, string title, string description = "")
    {
        this.Id = Guid.NewGuid();
        this._title = title;
        this._description = description;
        this.Creator = creator;
    }

    /// <inheritdoc/>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Gets iD for this card.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets or sets the title of this card.
    /// </summary>
    public string Title
    {
        get => this._title;
        set => this.SetField(ref this._title, value);
    }

    /// <summary>
    /// Gets or sets the description of this card.
    /// </summary>
    public string Description
    {
        get => this._description;
        set => this.SetField(ref this._description, value);
    }

    /// <summary>
    /// Gets the creator of this card.
    /// </summary>
    public Member Creator { get; private set; }

    /// <summary>
    /// Gets the dependencies that this card relies on.
    /// </summary>
    public IReadOnlyList<Card> Dependencies => this._dependencies;

    /// <summary>
    /// Gets or sets the assignee of this card.
    /// </summary>
    public Member? Assignee
    {
        get => this._assignee;
        set => this.SetField(ref this._assignee, value);
    }

    /// <summary>
    /// Gets or sets the due date of this card.
    /// </summary>
    public DateTime? DueDate
    {
        get => this._dueDate;
        set => this.SetField(ref this._dueDate, value);
    }

    /// <summary>
    /// Gets or sets the current status of this card.
    /// </summary>
    public CardStatus? Status
    {
        get
        {
            return this._status;
        }

        set
        {
            if (this._status == value)
            {
                return;
            }

            this._status = value;
            this.OnPropertyChanged();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether flag for if the card is waiting for assignment.
    /// </summary>
    public bool IsWaiting
    {
        get
        {
            return this._isWaiting;
        }

        set // SetField is not being u
        {
            if (this._isWaiting == value)
            {
                return;
            }

            this._isWaiting = value;
            this.OnPropertyChanged();
        }
    }

    /// <summary>
    /// Gets a value indicating whether flag for if this card counts for the capacity of a member.
    /// </summary>
    public virtual bool CountsForCapacity => true;

    /// <summary>
    /// Checks if a handler exists in the subscriber list.
    /// </summary>
    /// <param name="handler">Handler to check.</param>
    /// <returns>If the handler is subscribed.</returns>
    public bool HasPropertyChangedSubscriber(PropertyChangedEventHandler handler) => this.PropertyChanged?.GetInvocationList().Contains(handler) == true;

    /// <summary>
    /// Checks if the current card can be completed.
    /// </summary>
    /// <returns>Boolean if card can be completed or not.</returns>
    public virtual bool CanComplete()
    {
        return true;
    }

    /// <summary>Captures editable content without workflow state.</summary>
    /// <returns>An independent edit value.</returns>
    public abstract CardEditData CaptureEditDetails();

    /// <summary>Validates and applies editable content.</summary>
    /// <param name="details">Replacement content.</param>
    public void ApplyEditDetails(CardEditData details)
    {
        if (this.Status?.Status == "Done")
        {
            throw new InvalidOperationException("Completed cards cannot be edited.");
        }

        if (string.IsNullOrWhiteSpace(details.Title) || details.Description is null)
        {
            throw new ArgumentException("A card needs a title and description.", nameof(details));
        }

        this.ValidateEditDetails(details);
        this.Title = details.Title;
        this.Description = details.Description;
        this.DueDate = details.DueDate;
        this.ApplyTypeEditDetails(details);
    }

    /// <summary>
    /// Adds a card as a dependency of this card.
    /// </summary>
    /// <param name="card">Makes the passed card a dependency of this card.</param>
    public void AddDependency(Card card)
    {
        if (this._dependencies.Contains(card))
        {
            throw new InvalidOperationException("Dependency already exists.");
        }

        this._dependencies.Add(card);
    }

    /// <summary>
    /// Removes a card from the dependency.
    /// </summary>
    /// <param name="card">The passed card gets removed as a dependency.</param>
    public void RemoveDependency(Card card) => this._dependencies.Remove(card);

    /// <summary>Validates fields owned by this card type before any changes.</summary>
    /// <param name="details">Replacement content.</param>
    protected abstract void ValidateEditDetails(CardEditData details);

    /// <summary>Applies fields owned by this card type.</summary>
    /// <param name="details">Validated replacement content.</param>
    protected abstract void ApplyTypeEditDetails(CardEditData details);

    /// <summary>
    /// Action to be completed when a property is changed.
    /// </summary>
    /// <param name="propertyName">Name of the property changed.</param>
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Sets the field of a property.
    /// </summary>
    /// <param name="field">Field to set.</param>
    /// <param name="value">Value to set a field.</param>
    /// <param name="propertyName">Name of the property being modified.</param>
    /// <typeparam name="T">Type of the field.</typeparam>
    /// <returns>Success value.</returns>
    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (this.Status == new CardStatus("Done"))
        {
            throw new InvalidOperationException("Cannot edit a Card that has already been completed.");
        }

        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        this.OnPropertyChanged(propertyName);
        return true;
    }
}
