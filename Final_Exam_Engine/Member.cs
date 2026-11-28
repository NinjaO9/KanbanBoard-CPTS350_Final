// <copyright file="Member.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.ComponentModel;
using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine;

/// <summary>
/// Member using the app.
/// </summary>
public class Member
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Member"/> class.
    /// </summary>
    /// <param name="username">Username of the member.</param>
    /// <param name="email">Email of the member.</param>
    /// <param name="hashedPassword">Hashed password of the member.</param>
    /// <param name="capacity">Max capacity of the member.</param>
    public Member(string username, string email, string hashedPassword, uint capacity = 5)
    {
        this.Id = Guid.NewGuid();
        this.Username = username;
        this.Email = email;
        this.HashedPassword = hashedPassword;
        this.MaxCapacity = capacity;
    }

    /// <summary>
    /// Event to alert listeners on notification changes.
    /// </summary>
    public event Action<Card, string?>? CardNotificationReceived;

    /// <summary>
    /// Event to alert listeners on notification changes.
    /// </summary>
    public event Action<Board, string?>? BoardNotificationReceived;

    /// <summary>
    /// Gets id assigned to this member.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the username of this member.
    /// </summary>
    public string Username { get; private set; }

    /// <summary>
    /// Gets the email used by the member.
    /// </summary>
    // ReSharper disable once UnusedAutoPropertyAccessor.Global
    // Justification: Warning is appearing, even though the feature may be implemented later.
    public string Email { get; private set; }

    /// <summary>
    /// Gets the hashed password of the member.
    /// </summary>
    // ReSharper disable once UnusedAutoPropertyAccessor.Global
    // Justification: Warning is appearing, even though the feature may be implemented later.
    public string HashedPassword { get; private set; }

    /// <summary>
    /// Gets the max capacity of the member.
    /// </summary>
    public uint MaxCapacity { get; private set; }

    /// <summary>
    /// Gets the cards that this member is assigned to.
    /// </summary>
    public List<Card> AssignedCards { get; private set; } = [];

    /// <summary>
    /// Gets notifications that have been created for the member.
    /// </summary>
    // ReSharper disable once CollectionNeverQueried.Global
    // Justification: Warning is appearing, even though the feature may be implemented later.
    public List<CardNotification> Notifications { get; } = [];

    /// <summary>
    /// Gets the boards that the current user has access to.
    /// </summary>
    public List<Board> Boards { get; private set; } = [];

    /// <summary>
    /// Assigns a card to this user.
    /// </summary>
    /// <param name="card">The card being assigned.</param>
    /// <exception cref="InvalidOperationException">A max capacity user.</exception>
    public void AssignCard(Card card)
    {
        if (this.AssignedCards.Contains(card) || (card.Assignee is not null && card.Assignee != this))
        {
            throw new InvalidOperationException("Card is already assigned.");
        }

        this.AssignedCards.Add(card);
        if (card.Assignee != this)
        {
            card.Assignee = this;
        }

        this.WatchCard(card);
    }

    /// <summary>
    /// Removes a card from this user.
    /// </summary>
    /// <param name="card">The card being removed.</param>
    /// <exception cref="InvalidOperationException">A card does not exist.</exception>
    public void RemoveCard(Card card)
    {
        if (!this.AssignedCards.Remove(card))
        {
            throw new InvalidOperationException("Card does not exist.");
        }

        card.Assignee = null;
    }

    /// <summary>
    /// Watches a card's activities.
    /// </summary>
    /// <param name="card">Card to watch.</param>
    public void WatchCard(Card card)
    {
        card.PropertyChanged -= this.OnCardChanged;
        card.PropertyChanged += this.OnCardChanged;
    }

    /// <summary>Checks whether this member receives changes from a card.</summary>
    /// <param name="card">Card to check.</param>
    /// <returns>True when the member is subscribed.</returns>
    public bool IsSubscribedTo(Card card) => card.HasPropertyChangedSubscriber(this.OnCardChanged);

    /// <summary>
    /// Stops watching a card's actions.
    /// </summary>
    /// <param name="card">Card to be unwatched.</param>
    /// <exception cref="InvalidOperationException">A user that is assigned to a card attempts to unwatch it.</exception>
    public void UnwatchCard(Card card)
    {
        if (card.Assignee == this)
        {
            throw new InvalidOperationException("Cannot unwatch an assigned card.");
        }

        card.PropertyChanged -= this.OnCardChanged;
    }

    /// <summary>
    /// Gives the user access to a board.
    /// </summary>
    /// <param name="board">Board to give access to.</param>
    public void AddBoard(Board board)
    {
        this.Boards.Add(board);
    }

    /// <summary>
    /// Removes a board from the user's access.
    /// </summary>
    /// <param name="board">Board to be removed from access.</param>
    public void RemoveBoard(Board board)
    {
        this.Boards.Remove(board);
    }

    /// <summary>Removes a card from the assigned-card collection.</summary>
    /// <param name="card">Card to detach.</param>
    internal void DetachCard(Card card) => this.AssignedCards.Remove(card);

    /// <summary>
    /// Notifies listeners when a board changes.
    /// </summary>
    /// <param name="board">Board that changed.</param>
    /// <param name="description">Description of the change.</param>
    internal void NotifyBoardChanged(Board board, string description) => this.BoardNotificationReceived?.Invoke(board, description);

    /// <summary>
    /// Action to preform when a card is modified.
    /// </summary>
    /// <param name="sender">Sender of the event.</param>
    /// <param name="e">Arguements supplied with event invokation.</param>
    private void OnCardChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is Card card)
        {
            if (e.PropertyName is nameof(Card.Status) or nameof(Card.Assignee) or nameof(Card.DueDate) || (e.PropertyName == nameof(Card.IsWaiting) && !card.IsWaiting))
            {
                this.Notifications.Add(new CardNotification(card, e.PropertyName!, DateTimeOffset.Now));
            }

            this.CardNotificationReceived?.Invoke(card, e.PropertyName);
        }
    }
}
