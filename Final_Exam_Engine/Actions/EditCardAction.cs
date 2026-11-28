// <copyright file="EditCardAction.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;
using CardEditData = Final_Exam_Engine.CardEditDetails.CardEditDetails;

namespace Final_Exam_Engine.Actions;

/// <summary>Changes editable card content with undo support.</summary>
public sealed class EditCardAction : IUndoableAction
{
    /// <summary>Board containing the card.</summary>
    private readonly Board _board;

    /// <summary>Card being edited.</summary>
    private readonly Card _card;

    /// <summary>Member making the edit.</summary>
    private readonly Member _actor;

    /// <summary>Values before the edit.</summary>
    private readonly CardEditData _before;

    /// <summary>Requested replacement values.</summary>
    private readonly CardEditData _after;

    /// <summary>Whether the action has run before.</summary>
    private bool _hasExecuted;

    /// <summary>Initializes a new instance of the <see cref="EditCardAction"/> class.</summary>
    /// <param name="board">Board containing the card.</param>
    /// <param name="card">Card to edit.</param>
    /// <param name="details">Requested values.</param>
    /// <param name="actor">Member making the edit.</param>
    public EditCardAction(Board board, Card card, CardEditData details, Member actor)
    {
        this._board = board;
        this._card = card;
        this._actor = actor;
        this._before = CardEditData.FromCard(card);
        this._after = details.Snapshot();
    }

    /// <summary>Gets a value indicating whether the edit changes card content.</summary>
    public bool HasChanges => !this._before.ContentEquals(this._after);

    /// <inheritdoc />
    public void Execute()
    {
        if (this._hasExecuted)
        {
            this.RequireCurrent(this._before);
        }

        this.Apply(this._after);
        this._board.NotifyMembers(this._actor, this._hasExecuted ? $"Redid edit of '{this._card.Title}'" : $"Edited '{this._card.Title}'");
        this._hasExecuted = true;
    }

    /// <inheritdoc />
    public void Undo()
    {
        this.RequireCurrent(this._after);
        this.Apply(this._before);
        this._board.NotifyMembers(this._actor, $"Undid edit of '{this._card.Title}'");
    }

    /// <summary>Checks that later work has not changed the edited content.</summary>
    /// <param name="expected">Expected current values.</param>
    private void RequireCurrent(CardEditData expected)
    {
        if (!this._board.Cards.Contains(this._card) || !CardEditData.FromCard(this._card).ContentEquals(expected))
        {
            throw new InvalidOperationException("A later action changed this card's content.");
        }
    }

    /// <summary>Validates and applies editable values.</summary>
    /// <param name="details">Values to apply.</param>
    private void Apply(CardEditData details)
    {
        if (!this._board.Cards.Contains(this._card))
        {
            throw new InvalidOperationException("Card does not belong to this board.");
        }

        if (this._card.Status?.Status == "Done")
        {
            throw new InvalidOperationException("Completed cards cannot be edited.");
        }

        this._card.ApplyEditDetails(details);
    }
}