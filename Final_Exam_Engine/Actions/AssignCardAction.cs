// <copyright file="AssignCardAction.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine.Actions;

/// <summary>
/// Assigns a card and captures resulting workflow changes.
/// </summary>
public sealed class AssignCardAction : IUndoableAction
{
    /// <summary>Workflow changes caused by the assignment.</summary>
    private MovementChange? _change;

    /// <summary>The assignee before this action.</summary>
    private Member? _previousAssignee;

    /// <summary>Whether the new assignee already watched the card.</summary>
    private bool _assigneeWasWatching;

    /// <summary>
    /// Board affected by the action.
    /// </summary>
    private Board _board;

    /// <summary>
    /// Collection of boards that are also affected by the change.
    /// </summary>
    private IReadOnlyList<Board> _affectedBoards;

    /// <summary>
    /// Assignee to the card.
    /// </summary>
    private Member _assignee;

    /// <summary>
    /// Member that caused this change.
    /// </summary>
    private Member _actor;

    /// <summary>
    /// Card that was affected by the action.
    /// </summary>
    private Card _card;

    /// <summary>Initializes a new instance of the <see cref="AssignCardAction"/> class.</summary>
    /// <param name="board">Board containing the card.</param>
    /// <param name="card">Card to assign.</param>
    /// <param name="assignee">Member to assign.</param>
    /// <param name="actor">Member making the assignment.</param>
    /// <param name="affectedBoards">Boards affected by workflow changes.</param>
    public AssignCardAction(Board board, Card card, Member assignee, Member actor, IReadOnlyList<Board> affectedBoards)
    {
        this._board = board;
        this._card = card;
        this._assignee = assignee;
        this._actor = actor;
        this._previousAssignee = card.Assignee;
        this._affectedBoards = affectedBoards;
    }

    /// <inheritdoc />
    public void Execute()
    {
        if (this._change is null)
        {
            this._previousAssignee = this._card.Assignee;
            this._assigneeWasWatching = this._assignee.IsSubscribedTo(this._card);
            var before = MovementChange.CaptureBoards(this._affectedBoards);
            this._board.AssignCard(this._card, this._assignee, this._actor);
            this._change = MovementChange.Between(before, MovementChange.CaptureBoards(this._affectedBoards));
        }
        else
        {
            this.RequireAssignee(this._previousAssignee);
            this._change.ValidateRedo();
            this.ChangeAssignee(this._assignee);
            this._change.Redo();
            this._board.RecordActivity(this._actor, $"Redid assignment of '{this._card.Title}'");
        }
    }

    /// <inheritdoc />
    public void Undo()
    {
        this.RequireAssignee(this._assignee);
        this._change!.Undo();
        this.ChangeAssignee(this._previousAssignee);
        if (!this._assigneeWasWatching)
        {
            this._assignee.UnwatchCard(this._card);
        }

        this._board.RecordActivity(this._actor, $"Undid assignment of '{this._card.Title}'");
    }

    /// <summary>Checks that the assignee has not changed.</summary>
    /// <param name="expected">Expected assignee.</param>
    private void RequireAssignee(Member? expected)
    {
        if (this._card.Assignee != expected)
        {
            throw new InvalidOperationException("A later action changed this assignment.");
        }
    }

    /// <summary>Sets the assignee through the board.</summary>
    /// <param name="next">New assignee.</param>
    private void ChangeAssignee(Member? next)
    {
        this._board.ChangeAssignee(this._card, next);
    }
}
