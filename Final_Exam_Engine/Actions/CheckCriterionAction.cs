// <copyright file="CheckCriterionAction.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine.Actions;

/// <summary>Changes a feature criterion with undo support.</summary>
public sealed class CheckCriterionAction : IUndoableAction
{
    /// <summary>The criterion value before this action.</summary>
    private bool? _previous;

    /// <summary>Board containing the card.</summary>
    private Board _board;

    /// <summary>Feature card to update.</summary>
    private FeatureCard _card;

    /// <summary>Index of the criterion.</summary>
    private int _index;

    /// <summary>New checked state.</summary>
    private bool _isChecked;

    /// <summary>Member making the change.</summary>
    private Member _actor;

    /// <summary>Initializes a new instance of the <see cref="CheckCriterionAction"/> class.</summary>
    /// <param name="board">Board containing the card.</param>
    /// <param name="card">Feature card to update.</param>
    /// <param name="index">Index of the criterion.</param>
    /// <param name="isChecked">New checked state.</param>
    /// <param name="actor">Member making the change.</param>
    public CheckCriterionAction(Board board, FeatureCard card, int index, bool isChecked, Member actor)
    {
        this._board = board;
        this._card = card;
        this._index = index;
        this._isChecked = isChecked;
        this._actor = actor;
    }

    /// <inheritdoc />
    public void Execute()
    {
        this._board.RequireCard(this._card);
        this._board.RequireOwnerOrAssignee(this._card, this._actor);
        if (this._previous is null)
        {
            var previous = this._card.Criteria[this._index].IsChecked;
            this._card.SetCriterionChecked(this._index, this._isChecked);
            this._previous = previous;
            this._board.NotifyMembers(this._actor, $"Updated acceptance criterion on '{this._card.Title}'");
        }
        else
        {
            this.RequireCurrent(this._previous.Value);
            this._card.SetCriterionChecked(this._index, this._isChecked);
            this._board.NotifyMembers(this._actor, $"Redid criterion change on '{this._card.Title}'");
        }
    }

    /// <inheritdoc />
    public void Undo()
    {
        this.RequireCurrent(this._isChecked);
        this._card.SetCriterionChecked(this._index, this._previous!.Value);
        this._board.NotifyMembers(this._actor, $"Undid criterion change on '{this._card.Title}'");
    }

    /// <summary>Checks that the criterion has not changed.</summary>
    /// <param name="expected">Expected checked state.</param>
    private void RequireCurrent(bool expected)
    {
        if (this._card.Criteria[this._index].IsChecked != expected)
        {
            throw new InvalidOperationException("A later action changed this criterion.");
        }
    }
}