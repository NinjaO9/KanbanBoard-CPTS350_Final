// <copyright file="WatchCardActionTests.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine;

namespace Final_Exam_Tests;

/// <summary>
/// Tests undo history for card subscriptions.
/// </summary>
[TestFixture]
public class WatchCardActionTests
{
    /// <summary>
    /// Watching an already watched card does not add an undo action.
    /// </summary>
    [Test]
    public void RepeatedWatchDoesNotReplaceCardCreationInUndoHistory()
    {
        var owner = new Member("owner", "owner@example.com", "hash");
        var controller = new ApplicationController { CurrentMember = owner };
        var board = controller.CreateBoard("SoftwareProjectTemplate", "Sprint");
        controller.SelectBoard(board);
        var card = controller.CreateCard("BugCard", "Bug", string.Empty);

        Assert.Throws<InvalidOperationException>(() =>
        {
            controller.WatchCard(card);
        });
        controller.Undo();

        Assert.That(board.Cards, Does.Not.Contain(card));
    }

    /// <summary>
    /// Stopping an unwatched card does not add an undo action.
    /// </summary>
    [Test]
    public void RepeatedStopWatchingDoesNotReplaceFirstStopInUndoHistory()
    {
        var owner = new Member("owner", "owner@example.com", "hash");
        var controller = new ApplicationController { CurrentMember = owner };
        var board = controller.CreateBoard("SoftwareProjectTemplate", "Sprint");
        controller.SelectBoard(board);
        var card = controller.CreateCard("BugCard", "Bug", string.Empty);

        controller.StopWatchingCard(card);
        Assert.Throws<InvalidOperationException>(() =>
        {
            controller.StopWatchingCard(card);
        });
        controller.Undo();

        Assert.That(owner.IsSubscribedTo(card), Is.True);
    }
}