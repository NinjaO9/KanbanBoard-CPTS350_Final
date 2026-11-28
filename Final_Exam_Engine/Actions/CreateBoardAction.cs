// <copyright file="CreateBoardAction.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine.Actions;

/// <summary>
/// Creates a board with undo support.
/// </summary>
internal sealed class CreateBoardAction : IUndoableAction
{
    /// <summary>
    /// Tracks whether the action has run before.'
    /// </summary>
    private bool _hasExecuted;

    /// <summary>
    /// Board to create.
    /// </summary>
    private Board _board;

    /// <summary>
    /// Member who owns the board.
    /// </summary>
    private Member _owner;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateBoardAction"/> class.
    /// </summary>
    /// <param name="board">Board to create.</param>
    /// <param name="owner">Member who owns the board.</param>
    public CreateBoardAction(Board board, Member owner)
    {
        this._board = board;
        this._owner = owner;
    }

    /// <inheritdoc />
    public void Execute()
    {
        if (this._owner.Boards.Contains(this._board))
        {
            throw new InvalidOperationException("Board is already available to its owner.");
        }

        this._owner.AddBoard(this._board);
        this._board.RecordActivity(this._owner, this._hasExecuted ? "Redid board creation" : "Created board");
        this._hasExecuted = true;
    }

    /// <inheritdoc />
    public void Undo()
    {
        if (this._board.Cards.Count > 0 || this._board.Members.Count > 0)
        {
            throw new InvalidOperationException("A later action changed this board.");
        }

        this._owner.RemoveBoard(this._board);
        this._board.RecordActivity(this._owner, "Undid board creation");
    }
}
