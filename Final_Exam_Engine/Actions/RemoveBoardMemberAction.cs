// <copyright file="RemoveBoardMemberAction.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine.Actions;

/// <summary>Removes a board member with undo support.</summary>
public sealed class RemoveBoardMemberAction : IUndoableAction
{
    /// <summary>Board losing the member.</summary>
    private readonly Board _board;

    /// <summary>Member being removed.</summary>
    private readonly Member _member;

    /// <summary>Owner making the change.</summary>
    private readonly Member _actor;

    /// <summary>Card subscriptions to restore on undo.</summary>
    private Card[] _watchedCards = [];

    /// <summary>Whether the action has run before.</summary>
    private bool _hasExecuted;

    /// <summary>Initializes a new instance of the <see cref="RemoveBoardMemberAction"/> class.</summary>
    /// <param name="board">Board losing the member.</param>
    /// <param name="member">Member to remove.</param>
    /// <param name="actor">Board owner making the change.</param>
    public RemoveBoardMemberAction(Board board, Member member, Member actor)
    {
        this._board = board;
        this._member = member;
        this._actor = actor;
    }

    /// <inheritdoc />
    public void Execute()
    {
        if (!this._board.Members.Contains(this._member))
        {
            throw new InvalidOperationException("Member does not belong to the board.");
        }

        var watchedCards = this._board.Cards.Where(this._member.IsSubscribedTo).ToArray();
        if (this._hasExecuted && !watchedCards.ToHashSet().SetEquals(this._watchedCards))
        {
            throw new InvalidOperationException("A later action changed this member's card subscriptions.");
        }

        this._board.RemoveMember(this._member.Id);
        if (!this._hasExecuted)
        {
            this._watchedCards = watchedCards;
        }

        this._board.NotifyMembers(this._actor, this._hasExecuted ? $"Redid removing {this._member.Username}" : $"Removed {this._member.Username}");
        this._hasExecuted = true;
    }

    /// <inheritdoc />
    public void Undo()
    {
        if (this._board.Members.Contains(this._member) || this._watchedCards.Any(card => !this._board.Cards.Contains(card)))
        {
            throw new InvalidOperationException("A later action changed this board's membership or cards.");
        }

        this._board.AddMember(this._member);
        foreach (var card in this._watchedCards)
        {
            this._member.WatchCard(card);
        }

        this._board.NotifyMembers(this._actor, $"Undid removing {this._member.Username}");
    }
}