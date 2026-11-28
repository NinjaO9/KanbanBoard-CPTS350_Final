// <copyright file="UndoRedoManager.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine;

/// <summary>
/// Handles the creation and modification of actions.
/// </summary>
public class UndoRedoManager
{
    /// <summary>
    /// Collection of actions to be undone.
    /// </summary>
    private Stack<IUndoableAction> _undoStack;

    /// <summary>
    /// Collection of actions to be redone.
    /// </summary>
    private Stack<IUndoableAction> _redoStack;

    /// <summary>
    /// Initializes a new instance of the <see cref="UndoRedoManager"/> class.
    /// </summary>
    public UndoRedoManager()
    {
        this._undoStack = new Stack<IUndoableAction>();
        this._redoStack = new Stack<IUndoableAction>();
    }

    /// <summary>
    /// Adds an action to the undo stack.
    /// </summary>
    /// <param name="action">Action to be added.</param>
    public void AddAction(IUndoableAction action)
    {
        this._undoStack.Push(action);
        this._redoStack.Clear();
    }

    /// <summary>
    /// Undoes an action from the undo stack.
    /// </summary>
    /// <exception cref="InvalidOperationException">The undo stack is empty.</exception>
    public void Undo()
    {
        if (this._undoStack.Count == 0)
        {
            throw new InvalidOperationException("Nothing to undo.");
        }

        var action = this._undoStack.Peek();
        action.Undo();
        this._undoStack.Pop();
        this._redoStack.Push(action);
    }

    /// <summary>
    /// Redoes an action.
    /// </summary>
    /// <exception cref="InvalidOperationException">The redo stack is empty.</exception>
    public void Redo()
    {
        if (this._redoStack.Count == 0)
        {
            throw new InvalidOperationException("Nothing to redo.");
        }

        var action = this._redoStack.Peek();
        action.Execute();
        this._redoStack.Pop();
        this._undoStack.Push(action);
    }
}
