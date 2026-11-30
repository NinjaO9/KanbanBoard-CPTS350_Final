// <copyright file="BoardHistoryTests.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine;
using Final_Exam_Engine.BoardTemplates;

namespace Final_Exam_Tests;

/// <summary>Tests the board activity record.</summary>
[TestFixture]
public class BoardHistoryTests
{
    /// <summary>
    /// Expected results from the board history test.
    /// </summary>
    private static readonly string[] Expected = new[]
            {
                "owner: Created card 'Bug'",
                "owner: Undid creation of 'Bug'",
                "owner: Redid creation of 'Bug'",
            };

    /// <summary>Records each announced action, including undo and redo, on its own board.</summary>
    [Test]
    public void TestBoardHistoryRecordsAnnouncedActions()
    {
        var owner = new Member("owner", "owner@example.com", "hash");
        var board = new Board(new SoftwareProjectTemplate(), owner, "Sprint");
        var otherBoard = new Board(new SoftwareProjectTemplate(), owner, "Other");
        owner.AddBoard(board);
        var controller = new ApplicationController { CurrentMember = owner };
        controller.SelectBoard(board);
        var historyChanges = 0;
        board.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(Board.History))
            {
                historyChanges++;
            }
        };

        controller.CreateCard("BugCard", "Bug", string.Empty);
        controller.Undo();
        controller.Redo();

        Assert.Multiple(() =>
        {
            Assert.That(board.History.Select(entry => entry.Message), Is.EqualTo(Expected));
            Assert.That(board.History.All(entry => entry.At != default), Is.True);
            Assert.That(historyChanges, Is.EqualTo(3));
            Assert.That(otherBoard.History, Is.Empty);
        });
    }
}