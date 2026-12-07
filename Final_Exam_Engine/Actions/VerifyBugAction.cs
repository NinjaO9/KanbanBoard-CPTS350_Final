// <copyright file="VerifyBugAction.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine.Actions;

/// <summary>Verifies a bug with undo support.</summary>
public sealed class VerifyBugAction : IUndoableAction
{
    /// <summary>The verifier before this action.</summary>
    private Member? _previousVerifier;

    /// <summary>Tracks whether the action has run before.</summary>
    private bool _hasExecuted;

    /// <summary>Board containing the bug.</summary>
    private Board _board;

    /// <summary>Bug card to verify.</summary>
    private BugCard _card;

    /// <summary>Member verifying the bug.</summary>
    private Member _actor;

    /// <summary>Initializes a new instance of the <see cref="VerifyBugAction"/> class.</summary>
    /// <param name="board">Board containing the bug.</param>
    /// <param name="card">Bug card to verify.</param>
    /// <param name="actor">Member verifying the bug.</param>
    public VerifyBugAction(Board board, BugCard card, Member actor)
    {
        this._board = board;
        this._card = card;
        this._actor = actor;
    }

    /// <inheritdoc />
    public void Execute()
    {
        this._board.RequireCard(this._card);
        this._board.RequireBoardMember(this._actor);
        if (!this._hasExecuted)
        {
            this._previousVerifier = this._card.Verifier;
            this._card.Verify(this._actor);
            this._board.NotifyMembers(this._actor, $"Verified '{this._card.Title}'");
            this._hasExecuted = true;
        }
        else
        {
            this.RequireVerifier(this._previousVerifier);
            this._card.Verify(this._actor);
            this._board.NotifyMembers(this._actor, $"Redid verification of '{this._card.Title}'");
        }
    }

    /// <inheritdoc />
    public void Undo()
    {
        this.RequireVerifier(this._actor);
        this._card.Verifier = this._previousVerifier;
        this._board.NotifyMembers(this._actor, $"Undid verification of '{this._card.Title}'");
    }

    /// <summary>Checks that the verifier has not changed.</summary>
    /// <param name="expected">Expected verifier.</param>
    private void RequireVerifier(Member? expected)
    {
        if (this._card.Verifier != expected)
        {
            throw new InvalidOperationException("A later action changed this verification.");
        }
    }
}