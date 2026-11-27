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
    /// The current capacity of the member to take tasks.
    /// </summary>
    private uint _capacity;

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
        this._capacity = capacity;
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
    public string Email { get; private set; }

    /// <summary>
    /// Gets the hashed password of the member.
    /// </summary>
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
        if (card.CountsForCapacity && this._capacity == 0)
        {
            throw new InvalidOperationException("This member's capacity is full.");
        }

        this.AssignedCards.Add(card);
        card.Assignee = this;
        if (card.CountsForCapacity)
        {
            this._capacity--;
        }

        card.PropertyChanged += this.OnCardChanged;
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

        if (card.CountsForCapacity)
        {
            this._capacity++;
        }

        card.PropertyChanged -= this.OnCardChanged;
    }

    /// <summary>
    /// Watches a card's activities.
    /// </summary>
    /// <param name="card">Card to watch.</param>
    public void WatchCard(Card card)
    {
        // dedupe
        card.PropertyChanged -= this.OnCardChanged;
        card.PropertyChanged += this.OnCardChanged;
    }

    /// <summary>
    /// Stops watching a card's actions.
    /// </summary>
    /// <param name="card">Card to be unwatched.</param>
    /// <exception cref="InvalidOperationException">A user that is assigned to a card attempts to unwatch it.</exception>
    public void UnwatchCard(Card card)
    {
        if (this.AssignedCards.Contains(card))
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

    /// <summary>
    /// Action to preform when a card is modified.
    /// </summary>
    /// <param name="sender">Sender of the event.</param>
    /// <param name="e">Arguements supplied with event invokation.</param>
    private void OnCardChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is Card card)
        {
            this.CardNotificationReceived?.Invoke(card, e.PropertyName);
        }
    }

    /// <summary>
    /// Action to preform when a board is modified.
    /// </summary>
    /// <param name="sender">Sender of the event.</param>
    /// <param name="e">Arguments supplied with event invokation.</param>
    private void OnBoardChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is Board board)
        {
            this.BoardNotificationReceived?.Invoke(board, e.PropertyName);
        }
    }
}
