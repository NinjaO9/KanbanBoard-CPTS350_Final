// <copyright file="UndoRedoTests.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine;

namespace Final_Exam_Tests;

/// <summary>
/// Tests the history and execution order of undoable actions.
/// </summary>
[TestFixture]
public class UndoRedoTests
{
    /// <summary>
    /// Undo and redo manager for testing.
    /// </summary>
    private UndoRedoManager _manager = null!;

    /// <summary>
    /// Starts each test with empty undo and redo histories.
    /// </summary>
    [SetUp]
    public void SetUp() => this._manager = new UndoRedoManager();

    /// <summary>
    /// An empty manager cannot undo or redo an action.
    /// </summary>
    [Test]
    public void TestEmptyHistoryCannotBeUndoneOrRedone()
    {
        Assert.Multiple(() =>
        {
            Assert.Throws<InvalidOperationException>(() => this._manager.Undo());
            Assert.Throws<InvalidOperationException>(() => this._manager.Redo());
        });
    }

    /// <summary>
    /// Tests that adding an action does not run it.
    /// </summary>
    [Test]
    public void TestAddingActionDoesNotExecuteIt()
    {
        var executions = 0;
        this._manager.AddAction(new RecordingAction(() => executions++, () => { }));

        Assert.That(executions, Is.Zero);
    }

    /// <summary>
    /// Tests that undo restores the preceding values in reverse action order.
    /// </summary>
    [Test]
    public void TestUndoRestoresValuesInReverseOrder()
    {
        var value = 0;
        var first = new RecordingAction(() => value = 1, () => value = 0);
        var second = new RecordingAction(() => value = 2, () => value = 1);
        first.Execute();
        this._manager.AddAction(first);
        second.Execute();
        this._manager.AddAction(second);

        this._manager.Undo();
        Assert.That(value, Is.EqualTo(1));
        this._manager.Undo();
        Assert.That(value, Is.Zero);
        Assert.Throws<InvalidOperationException>(() => this._manager.Undo());
    }

    /// <summary>
    /// Tests redo reapplies undone actions in their original order.
    /// </summary>
    [Test]
    public void TestRedoRestoresValuesInOriginalOrder()
    {
        var value = 0;
        var first = new RecordingAction(() => value = 1, () => value = 0);
        var second = new RecordingAction(() => value = 2, () => value = 1);
        first.Execute();
        this._manager.AddAction(first);
        second.Execute();
        this._manager.AddAction(second);
        this._manager.Undo();
        this._manager.Undo();

        this._manager.Redo();
        Assert.That(value, Is.EqualTo(1));
        this._manager.Redo();
        Assert.That(value, Is.EqualTo(2));
        Assert.Throws<InvalidOperationException>(() => this._manager.Redo());
    }

    /// <summary>
    /// Tests a new action discards the redo branch after an undo.
    /// </summary>
    [Test]
    public void TestNewActionClearsRedoHistory()
    {
        this._manager.AddAction(new RecordingAction(() => { }, () => { }));
        this._manager.Undo();

        this._manager.AddAction(new RecordingAction(() => { }, () => { }));

        Assert.Throws<InvalidOperationException>(() => this._manager.Redo());
        Assert.DoesNotThrow(() => this._manager.Undo());
    }

    /// <summary>
    /// Tests that managers maintain separate histories.
    /// </summary>
    [Test]
    public void TestSeparateManagersHaveIndependentHistories()
    {
        var second = new UndoRedoManager();
        var calls = 0;
        this._manager.AddAction(new RecordingAction(() => { }, () => calls++));

        Assert.Throws<InvalidOperationException>(() => second.Undo());
        this._manager.Undo();

        Assert.That(calls, Is.EqualTo(1));
    }

    /// <summary>
    /// Tests that a failed undo leaves the action available for another attempt.
    /// </summary>
    [Test]
    public void TestFailedUndoKeepsActionAvailableForRetry()
    {
        var attempts = 0;
        this._manager.AddAction(
            new RecordingAction(
            () => { },
            () =>
        {
            attempts++;
            if (attempts == 1)
            {
                throw new InvalidOperationException("Temporary failure");
            }
        }));

        Assert.Throws<InvalidOperationException>(() => this._manager.Undo());
        Assert.DoesNotThrow(() => this._manager.Undo());
        Assert.That(attempts, Is.EqualTo(2));
    }

    /// <summary>
    /// Tests that a failed redo leaves the action available for another attempt.
    /// </summary>
    [Test]
    public void TestFailedRedoKeepsActionAvailableForRetry()
    {
        var attempts = 0;

        // Really weird formatting enforced by stylecop.
        this._manager.AddAction(
            new RecordingAction(
            () =>
            {
                attempts++;
                if (attempts == 1)
                {
                    throw new InvalidOperationException("Temporary failure");
                }
            },
            () => { }));
        this._manager.Undo();

        Assert.Throws<InvalidOperationException>(() => this._manager.Redo());
        Assert.DoesNotThrow(() => this._manager.Redo());
        Assert.That(attempts, Is.EqualTo(2));
    }

    /// <summary>
    /// Dummy class for running tests.
    /// </summary>
    /// <param name="execute">Action on Execute.</param>
    /// <param name="undo">Action on undo.</param>
    private sealed class RecordingAction(Action execute, Action undo) : IUndoableAction
    {
        /// <inheritdoc/>
        public void Execute() => execute();

        /// <inheritdoc/>
        public void Undo() => undo();
    }
}