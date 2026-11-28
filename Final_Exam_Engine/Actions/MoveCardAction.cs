// <copyright file="MoveCardAction.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine.Actions;

/// <summary>Moves a card and captures resulting workflow changes.</summary>
internal sealed class MoveCardAction : IUndoableAction
{
    /// <summary>Workflow changes caused by the move.</summary>
    private MovementChange? _change;

    /// <summary>Board containing the card.</summary>
    private Board _board;

    /// <summary>Card to move.</summary>
    private Card _card;

    /// <summary>Destination status.</summary>
    private CardStatus _target;

    /// <summary>Member moving the card.</summary>
    private Member _actor;

    /// <summary>Boards affected by workflow changes.</summary>
    private IReadOnlyList<Board> _affectedBoards;

    /// <summary>Initializes a new instance of the <see cref="MoveCardAction"/> class.</summary>
    /// <param name="board">Board containing the card.</param>
    /// <param name="card">Card to move.</param>
    /// <param name="target">Destination status.</param>
    /// <param name="actor">Member moving the card.</param>
    /// <param name="affectedBoards">Boards affected by workflow changes.</param>
    public MoveCardAction(Board board, Card card, CardStatus target, Member actor, IReadOnlyList<Board> affectedBoards)
    {
        this._board = board;
        this._card = card;
        this._target = target;
        this._actor = actor;
        this._affectedBoards = affectedBoards;
    }

    /// <inheritdoc />
    public void Execute()
    {
        if (this._change is null)
        {
            var before = MovementChange.CaptureBoards(this._affectedBoards);
            this._board.MoveCard(this._card, this._target, this._actor);
            this._change = MovementChange.Between(before, MovementChange.CaptureBoards(this._affectedBoards));
        }
        else
        {
            this._change.Redo();
            this._board.RecordActivity(this._actor, $"Redid move of '{this._card.Title}'");
        }
    }

    /// <inheritdoc />
    public void Undo()
    {
        this._change!.Undo();
        this._board.RecordActivity(this._actor, $"Undid move of '{this._card.Title}'");
    }
}
