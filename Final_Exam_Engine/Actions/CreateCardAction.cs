// <copyright file="CreateCardAction.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine.Actions;

/// <summary>Creates a card with undo support.</summary>
internal sealed class CreateCardAction : IUndoableAction
{
    /// <summary>Tracks whether the action has run before.</summary>
    private bool _hasExecuted;

    /// <summary>Board to receive the card.</summary>
    private Board _board;

    /// <summary>Card to create.</summary>
    private Card _card;

    /// <summary>Member creating the card.</summary>
    private Member _actor;

    /// <summary>Initializes a new instance of the <see cref="CreateCardAction"/> class.</summary>
    /// <param name="board">Board to receive the card.</param>
    /// <param name="card">Card to create.</param>
    /// <param name="actor">Member creating the card.</param>
    public CreateCardAction(Board board, Card card, Member actor)
    {
        this._board = board;
        this._card = card;
        this._actor = actor;
    }

    /// <inheritdoc />
    public void Execute()
    {
        this._board.AddCard(this._card);
        this._board.RecordActivity(this._actor, this._hasExecuted ? $"Redid creation of '{this._card.Title}'" : $"Created card '{this._card.Title}'");
        this._hasExecuted = true;
    }

    /// <inheritdoc />
    public void Undo()
    {
        if (this._card.Status != this._board.GetCardStatusPath(this._card)[0] || this._board.Cards.Any(other => other != this._card && other.Dependencies.Contains(this._card)))
        {
            throw new InvalidOperationException("A later action changed this card.");
        }

        this._board.RemoveCard(this._card.Id);
        this._board.RecordActivity(this._actor, $"Undid creation of '{this._card.Title}'");
    }
}
