// <copyright file="IUndoableAction.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine;

/// <summary>
/// Interface to handle undoable actions.
/// </summary>
public interface IUndoableAction
{
    /// <summary>
    /// Execute the action.
    /// </summary>
    public void Execute();

    /// <summary>
    /// Undo the action.
    /// </summary>
    public void Undo();

}