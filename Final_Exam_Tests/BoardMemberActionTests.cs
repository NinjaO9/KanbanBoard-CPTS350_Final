// <copyright file="BoardMemberActionTests.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine;

namespace Final_Exam_Tests;

/// <summary>Tests undoable board membership changes.</summary>
[TestFixture]
public class BoardMemberActionTests
{
    /// <summary>Checks that adding a member can be undone and redone.</summary>
    [Test]
    public void AddMemberUndoRedoRestoresBoardAccess()
    {
        var owner = new Member("owner", "owner@example.com", "hash");
        var member = new Member("member", "member@example.com", "hash");
        var controller = new ApplicationController { CurrentMember = owner };
        var board = controller.CreateBoard("SoftwareProjectTemplate", "Sprint");
        controller.SelectBoard(board);

        controller.AddBoardMember(member);
        Assert.Multiple(() =>
        {
            Assert.That(board.Members, Does.Contain(member));
            Assert.That(member.Boards, Does.Contain(board));
        });

        controller.Undo();
        Assert.Multiple(() =>
        {
            Assert.That(board.Members, Does.Not.Contain(member));
            Assert.That(member.Boards, Does.Not.Contain(board));
        });

        controller.Redo();
        Assert.Multiple(() =>
        {
            Assert.That(board.Members, Does.Contain(member));
            Assert.That(member.Boards, Does.Contain(board));
        });
    }

    /// <summary>Checks that removal undo restores only prior card subscriptions.</summary>
    [Test]
    public void RemoveMemberUndoRedoRestoresWatchedCards()
    {
        var owner = new Member("owner", "owner@example.com", "hash");
        var member = new Member("member", "member@example.com", "hash");
        var controller = new ApplicationController { CurrentMember = owner };
        var board = controller.CreateBoard("SoftwareProjectTemplate", "Sprint");
        controller.SelectBoard(board);
        var watched = controller.CreateCard("BugCard", "Watched", string.Empty);
        var unwatched = controller.CreateCard("BugCard", "Unwatched", string.Empty);
        controller.AddBoardMember(member);
        member.WatchCard(watched);

        controller.RemoveBoardMember(member);
        Assert.Multiple(() =>
        {
            Assert.That(board.Members, Does.Not.Contain(member));
            Assert.That(member.Boards, Does.Not.Contain(board));
            Assert.That(member.IsSubscribedTo(watched), Is.False);
        });

        controller.Undo();
        Assert.Multiple(() =>
        {
            Assert.That(board.Members, Does.Contain(member));
            Assert.That(member.Boards, Does.Contain(board));
            Assert.That(member.IsSubscribedTo(watched), Is.True);
            Assert.That(member.IsSubscribedTo(unwatched), Is.False);
        });

        controller.Redo();
        Assert.That(member.IsSubscribedTo(watched), Is.False);
        Assert.That(board.Members, Does.Not.Contain(member));
    }

    /// <summary>Checks that only the board owner can change membership.</summary>
    [Test]
    public void NonOwnerCannotChangeBoardMembers()
    {
        var owner = new Member("owner", "owner@example.com", "hash");
        var member = new Member("member", "member@example.com", "hash");
        var newcomer = new Member("newcomer", "newcomer@example.com", "hash");
        var controller = new ApplicationController { CurrentMember = owner };
        var board = controller.CreateBoard("SoftwareProjectTemplate", "Sprint");
        controller.SelectBoard(board);
        controller.AddBoardMember(member);

        controller.CurrentMember = member;
        controller.SelectBoard(board);
        Assert.Multiple(() =>
        {
            Assert.That(() => controller.AddBoardMember(newcomer), Throws.InvalidOperationException);
            Assert.That(() => controller.RemoveBoardMember(member), Throws.InvalidOperationException);
        });

        Assert.That(board.Members, Is.EqualTo(new[] { member }));
    }

    /// <summary>Checks that assigned members cannot be removed.</summary>
    [Test]
    public void RemoveMemberRejectsAssignedCards()
    {
        var owner = new Member("owner", "owner@example.com", "hash");
        var member = new Member("member", "member@example.com", "hash");
        var controller = new ApplicationController { CurrentMember = owner };
        var board = controller.CreateBoard("SoftwareProjectTemplate", "Sprint");
        controller.SelectBoard(board);
        controller.AddBoardMember(member);
        var card = controller.CreateCard("BugCard", "Assigned", string.Empty);
        controller.AssignCard(card, member);

        Assert.That(() => controller.RemoveBoardMember(member), Throws.InvalidOperationException);
        Assert.That(board.Members, Does.Contain(member));
        Assert.That(member.Boards, Does.Contain(board));
    }
}
