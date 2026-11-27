// <copyright file="Board.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.ComponentModel;
using System.Runtime.CompilerServices;
using Final_Exam_Engine.BoardTemplates;
using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine;

/// <summary>
/// Board class to handle owned cards and interactions.
/// </summary>
public class Board : INotifyPropertyChanged
{
    /// <summary>
    /// Template that this board follows.
    /// </summary>
    private readonly BoardTemplate _boardTemplate;

    /// <summary>
    /// Name of the board.
    /// </summary>
    private string _name;

    /// <summary>
    /// Initializes a new instance of the <see cref="Board"/> class.
    /// </summary>
    /// <param name="template">Template that this board follows.</param>
    /// <param name="owner">Owner of this board.</param>
    /// <param name="name">Name/Title of the board.</param>
    public Board(BoardTemplate template, Member owner, string name)
    {
        this._boardTemplate = template;
        this.Owner = owner;
        this._name = name;
        this.Name = name;
        this.PropertyChanged += this.OnCardPropertyChanged;
    }

    /// <inheritdoc/>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Gets supported card types for this board template.
    /// </summary>
    public IReadOnlyList<Type> SupportedCardTypes => this._boardTemplate.SupportedCardTypes;

    /// <summary>
    /// Gets supported card statuses for this board template.
    /// </summary>
    public IReadOnlyList<CardStatus> SupportedBoardStatuses => this._boardTemplate.SupportedBoardStatuses;

    /// <summary>
    /// Gets collection of cards that belong to this board.
    /// </summary>
    public List<Card> Cards { get; } = [];

    /// <summary>
    /// Gets or sets property to wrap the private name field.
    /// </summary>
    public string Name
    {
        get => this._name;
        set => this.SetField(ref this._name, value);
    }

    /// <summary>
    /// Gets the owner (creator) of the board.
    /// </summary>
    public Member Owner { get; }

    /// <summary>
    /// Gets members that also work on the board.
    /// </summary>
    public List<Member> Members { get; } = [];

    /// <summary>
    /// Adds a member to the worker list.
    /// </summary>
    /// <param name="member">Member that is being added to the board team.</param>
    public void AddMember(Member member)
    {
        this.Members.Add(member);
        throw new NotImplementedException();
    }

    /// <summary>
    /// Removes a member from the board team.
    /// </summary>
    /// <param name="memberId">ID of the member to remove.</param>
    /// <exception cref="Exception">Member is not in the team.</exception>
    public void RemoveMember(Guid memberId)
    {
        var member = this.Members.Find(member => member.Id == memberId);
        if (member == null)
        {
            throw new Exception("Member not found");
        }

        this.Members.Remove(member);

        // other ops
        throw new NotImplementedException();
    }

    /// <summary>
    /// Adds a card to this board's collection.
    /// </summary>
    /// <param name="card">Card to be added.</param>
    public void AddCard(Card card)
    {
        if (!this.SupportedCardTypes.Contains(card.GetType()))
        {
            throw new NotSupportedException($"Card type not supported by {this.GetType().Name}");
        }

        card.PropertyChanged += this.OnCardPropertyChanged;
        this.Cards.Add(card);
    }

    /// <summary>
    /// Removes card from the board's collection.
    /// </summary>
    /// <param name="cardId">ID of the card to be removed.</param>
    public void RemoveCard(Guid cardId)
    {
        var card = this.Cards.Find(card => card.Id == cardId);
        if (card == null)
        {
            throw new Exception("Card not found");
        }

        this.Cards.Remove(card);
        card.PropertyChanged -= this.OnCardPropertyChanged;
    }

    /// <summary>
    /// Actions to do when a property of the board is changed.
    /// </summary>
    /// <param name="propertyName">Name of the property changed.</param>
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Intermediate field setting.
    /// </summary>
    /// <param name="field">Field to be set.</param>
    /// <param name="value">Value to set the field.</param>
    /// <param name="propertyName">Name of the property being changed.</param>
    /// <typeparam name="T">Type of the field / value.</typeparam>
    /// <returns>Success value.</returns>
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

    /// <summary>
    /// Actions to complete when a property of the card is modified.
    /// </summary>
    /// <param name="sender">Sender of the call.</param>
    /// <param name="e">Arguments supplied.</param>
    private void OnCardPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        this._boardTemplate.HandleCardChange(sender, e);
    }
}