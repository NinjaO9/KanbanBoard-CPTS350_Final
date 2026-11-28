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
    /// Storage of pending moves for a card.
    /// </summary>
    private readonly Dictionary<Card, (CardStatus Target, Member Actor)> _pendingMoves = [];

    /// <summary>
    /// Template that this board follows.
    /// </summary>
    private readonly BoardTemplate _boardTemplate;

    /// <summary>
    /// Checks if there is currently a wait being processed.
    /// </summary>
    private bool _processingWaiting;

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
    /// Gets the supported statuses of a card.
    /// </summary>
    /// <param name="card">Card to check available statuses.</param>
    /// <returns>List of card statuses.</returns>
    public IReadOnlyList<CardStatus> GetCardStatusPath(Card card)
    {
        this.RequireCard(card);
        return this._boardTemplate.GetStatusPath(card);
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
        if (!this._boardTemplate.AllowsAdditionalMembers || member == this.Owner)
        {
            throw new InvalidOperationException("This member cannot be added to the board.");
        }

        if (this.Members.Contains(member))
        {
            return;
        }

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

        if (this.Cards.Contains(card))
        {
            throw new InvalidOperationException("Card is already on this board.");
        }

        var path = this._boardTemplate.GetStatusPath(card);
        if (card.Status is not null && !path.Contains(card.Status))
        {
            throw new InvalidOperationException("Card status is not allowed by this board template.");
        }

        if (!this._boardTemplate.AllowsAdditionalMembers && card.Assignee is not null && card.Assignee != this.Owner)
        {
            throw new InvalidOperationException("Personal cards must belong to the board owner.");
        }

        card.Status = path[0];
        this.Cards.Add(card);
        card.Creator.WatchCard(card);
        if (!this._boardTemplate.AllowsAdditionalMembers)
        {
            if (!this.Owner.AssignedCards.Contains(card))
            {
                this.Owner.AssignCard(card);
            }
        }

        this.OnPropertyChanged(nameof(this.Cards));
    }

    /// <summary>
    /// Assigns a card to a user.
    /// </summary>
    /// <param name="card">Card to assign.</param>
    /// <param name="assignee">The member being assigned.</param>
    /// <param name="actor">Member that assigned the card.</param>
    /// <exception cref="InvalidOperationException">An invalid state exists when assigning a card.</exception>
    public void AssignCard(Card card, Member assignee, Member actor)
    {
        this.RequireCard(card);
        if (card.Status?.Status == "Done")
        {
            throw new InvalidOperationException("Completed cards cannot be reassigned.");
        }

        if (actor != this.Owner && !this.Members.Contains(actor))
        {
            throw new InvalidOperationException("Only board members can assign cards.");
        }

        if (assignee != this.Owner && !this.Members.Contains(assignee))
        {
            throw new InvalidOperationException("Assignee must belong to the board.");
        }

        if (!this._boardTemplate.AllowsAdditionalMembers && assignee != this.Owner)
        {
            throw new InvalidOperationException("Personal cards belong to the board owner.");
        }

        if (card.Assignee == assignee)
        {
            return;
        }

        var previousAssignee = card.Assignee;
        this.ChangeAssignee(card, assignee);
        this.NotifyMembers(actor, $"Assigned '{card.Title}' to {assignee.Username}");
        if (card.Status?.Status == "Backlog")
        {
            this.MoveCard(card, this._boardTemplate.GetStatusPath(card)[1], actor);
        }

        if (previousAssignee is not null)
        {
            foreach (var board in previousAssignee.Boards)
            {
                board.ProcessWaitingCards();
            }
        }
    }

    /// <summary>
    /// Moves the card along the board.
    /// </summary>
    /// <param name="card">Card to move.</param>
    /// <param name="target">Target status.</param>
    /// <param name="actor">Member moving the card.</param>
    /// <exception cref="InvalidOperationException">Invalid state found.</exception>
    public void MoveCard(Card card, CardStatus target, Member actor)
    {
        this.RequireCard(card);
        if (actor != this.Owner && actor != card.Assignee)
        {
            throw new InvalidOperationException("Only the assignee or board owner can move this card.");
        }

        var path = this._boardTemplate.GetStatusPath(card);
        var currentIndex = path.ToList().IndexOf(card.Status!);
        var targetIndex = path.ToList().IndexOf(target);
        if (currentIndex < 0 || targetIndex < 0 || (targetIndex > currentIndex && targetIndex != currentIndex + 1) || targetIndex == currentIndex)
        {
            throw new InvalidOperationException("Card may move forward one status or back to an earlier status.");
        }

        if (target.Status == "Assigned" && card.Assignee is null)
        {
            throw new InvalidOperationException("A card needs an assignee before entering Assigned.");
        }

        if (target.Status == "Done" && !card.CanComplete())
        {
            throw new InvalidOperationException("This card has not met its completion requirements.");
        }

        if (this.IsBlocked(card, target))
        {
            if (this._pendingMoves.TryGetValue(card, out var pending) && pending.Target == target)
            {
                throw new InvalidOperationException("Card is already waiting for that move.");
            }

            this._pendingMoves[card] = (target, actor);
            card.IsWaiting = true;
            this.NotifyMembers(actor, $"'{card.Title}' is waiting to move to {target.Status}");
            return;
        }

        this._pendingMoves.Remove(card);
        card.IsWaiting = false;
        card.Status = target;
        this.NotifyMembers(actor, $"Moved '{card.Title}' to {target.Status}");
        if (target.Status == "Done")
        {
            this.CreateRecurringCopy(card, actor);
        }

        foreach (var board in card.Assignee?.Boards ?? [this])
        {
            board.ProcessWaitingCards();
        }

        this.ProcessWaitingCards();
    }

    /// <summary>
    /// Checks the criterion of a card.
    /// </summary>
    /// <param name="card">Card to check.</param>
    /// <param name="index">Index of thr criteria to check.</param>
    /// <param name="isChecked">New check status for the criterion.</param>
    /// <param name="actor">Member doing the action.</param>
    /// <exception cref="InvalidOperationException">Invalid state.</exception>
    public void CheckCriterion(FeatureCard card, int index, bool isChecked, Member actor)
    {
        this.RequireCard(card);
        if (actor != this.Owner && actor != card.Assignee)
        {
            throw new InvalidOperationException("Only the owner or assignee can update criteria.");
        }

        card.SetCriterionChecked(index, isChecked);
        this.NotifyMembers(actor, $"Updated acceptance criterion on '{card.Title}'");
    }

    /// <summary>
    /// Verifies a bug for a card.
    /// </summary>
    /// <param name="card">Card to verify bug for.</param>
    /// <param name="actor">member completing action.</param>
    /// <exception cref="InvalidOperationException">Invalid state.</exception>
    public void VerifyBug(BugCard card, Member actor)
    {
        this.RequireCard(card);
        if (actor != this.Owner && !this.Members.Contains(actor))
        {
            throw new InvalidOperationException("Only a board member can verify a bug.");
        }

        card.Verify(actor);
        this.NotifyMembers(actor, $"Verified '{card.Title}'");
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