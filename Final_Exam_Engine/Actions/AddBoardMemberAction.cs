// <copyright file="AddBoardMemberAction.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine.Actions;

/// <summary>Adds a board member with undo support.</summary>
public sealed class AddBoardMemberAction : IUndoableAction
{
    /// <summary>Board receiving the member.</summary>
    private readonly Board _board;

    /// <summary>Member being added.</summary>
    private readonly Member _member;

    /// <summary>Owner making the change.</summary>
    private readonly Member _actor;

    /// <summary>Whether the action has run before.</summary>
    private bool _hasExecuted;

    /// <summary>Initializes a new instance of the <see cref="AddBoardMemberAction"/> class.</summary>
    /// <param name="board">Board receiving the member.</param>
    /// <param name="member">Member to add.</param>
    /// <param name="actor">Board owner making the change.</param>
    public AddBoardMemberAction(Board board, Member member, Member actor)
    {
        this._board = board;
        this._member = member;
        this._actor = actor;
    }

    /// <inheritdoc />
    public void Execute()
    {
        if (this._board.Members.Contains(this._member))
        {
            throw new InvalidOperationException("Member already belongs to the board.");
        }

        this._board.AddMember(this._member);
        this._board.NotifyMembers(this._actor, this._hasExecuted ? $"Redid adding {this._member.Username}" : $"Added {this._member.Username}");
        this._hasExecuted = true;
    }

    /// <inheritdoc />
    public void Undo()
    {
        if (!this._board.Members.Contains(this._member))
        {
            throw new InvalidOperationException("Member is not a worker for this board.");
        }

        this._board.RemoveMember(this._member.Id);
        this._board.NotifyMembers(this._actor, $"Undid adding {this._member.Username}");
    }
}