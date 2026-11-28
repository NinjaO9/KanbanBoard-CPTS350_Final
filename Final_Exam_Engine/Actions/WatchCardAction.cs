// <copyright file="WatchCardAction.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine.Actions;

/// <summary>Changes a card subscription with undo support.</summary>
internal sealed class WatchCardAction : IUndoableAction
{
    /// <summary>Tracks whether the action has run before.</summary>
    private bool _hasExecuted;

    /// <summary>Board containing the card.</summary>
    private Board _board;

    /// <summary>Card to watch or unwatch.</summary>
    private Card _card;

    /// <summary>Member changing the subscription.</summary>
    private Member _actor;

    /// <summary>Whether to watch the card.</summary>
    private bool _watch;

    /// <summary>Initializes a new instance of the <see cref="WatchCardAction"/> class.</summary>
    /// <param name="board">Board containing the card.</param>
    /// <param name="card">Card to watch or unwatch.</param>
    /// <param name="actor">Member changing the subscription.</param>
    /// <param name="watch">Whether to watch the card.</param>
    public WatchCardAction(Board board, Card card, Member actor, bool watch)
    {
        this._board = board;
        this._card = card;
        this._actor = actor;
        this._watch = watch;
    }

    /// <inheritdoc />
    public void Execute()
    {
        if (this._hasExecuted)
        {
            if (this._watch)
            {
                this._actor.WatchCard(this._card);
            }
            else
            {
                this._actor.UnwatchCard(this._card);
            }

            this._board.RecordActivity(this._actor, this._watch ? $"Redid watch of '{this._card.Title}'" : $"Redid stop watching '{this._card.Title}'");
            return;
        }

        if (this._watch)
        {
            this._actor.WatchCard(this._card);
        }
        else
        {
            this._actor.UnwatchCard(this._card);
        }

        this._board.RecordActivity(this._actor, this._watch ? $"Started watching '{this._card.Title}'" : $"Stopped watching '{this._card.Title}'");
        this._hasExecuted = true;
    }

    /// <inheritdoc />
    public void Undo()
    {
        if (this._watch && this._card.Assignee == this._actor)
        {
            throw new InvalidOperationException("The member is now assigned to this card.");
        }

        if (this._watch)
        {
            this._actor.UnwatchCard(this._card);
        }
        else
        {
            this._actor.WatchCard(this._card);
        }

        this._board.RecordActivity(this._actor, this._watch ? $"Undid watch of '{this._card.Title}'" : $"Undid stop watching '{this._card.Title}'");
    }
}