// <copyright file="ControllerTests.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Reflection;
using Final_Exam_Engine;
using Final_Exam_Engine.BoardTemplates;
using Final_Exam_Engine.Cards;

namespace Final_Exam_Tests;

/// <summary>Tests board and card operations through the controller.</summary>
[TestFixture]
public class ControllerTests
{
    /// <summary>Member used by each test.</summary>
    private Member _member = null!;

    /// <summary>Creates a member for the test.</summary>
    [SetUp]
    public void SetUp() => this._member = new Member("member", "member@example.com", "hash");

    /// <summary>Checks that card creation requires an active context.</summary>
    [Test]
    public void TestCreatingCardRequiresActiveBoardAndMember()
    {
        var controller = new ApplicationController();
        Assert.That(controller.CanCreateCard(), Is.False);
        Assert.Throws<InvalidOperationException>(() => controller.CreateCard("BugCard", "Bug", string.Empty));

        SetCurrentBoard(controller, new Board(new SoftwareProjectTemplate(), this._member, "Sprint"));
        Assert.That(controller.CanCreateCard(), Is.True);
        Assert.Throws<InvalidOperationException>(() => controller.CreateCard("BugCard", "Bug", string.Empty));
    }

    /// <summary>Checks that card creation adds a supported type.</summary>
    [Test]
    public void TestCreatingCardAddsSupportedTypeToCurrentBoard()
    {
        var board = new Board(new SoftwareProjectTemplate(), this._member, "Sprint");
        var controller = new ApplicationController { CurrentMember = this._member };
        SetCurrentBoard(controller, board);

        controller.CreateCard("BugCard", "Bug", string.Empty);

        Assert.Multiple(() =>
        {
            Assert.That(board.Cards, Has.Count.EqualTo(1));
            Assert.That(board.Cards[0], Is.TypeOf<BugCard>());
            Assert.That(board.Cards[0].Creator, Is.SameAs(this._member));
        });
    }

    /// <summary>Checks that card details are retained.</summary>
    [Test]
    public void TestCreatingCardWithInformationKeepsRequestedTitleAndDescription()
    {
        var board = new Board(new SoftwareProjectTemplate(), this._member, "Sprint");
        var controller = new ApplicationController { CurrentMember = this._member };
        SetCurrentBoard(controller, board);

        var card = controller.CreateCard("FeatureCard", "Search", "Find cards by keyword");

        Assert.Multiple(() =>
        {
            Assert.That(card, Is.TypeOf<FeatureCard>());
            Assert.That(card.Title, Is.EqualTo("Search"));
            Assert.That(card.Description, Is.EqualTo("Find cards by keyword"));
            Assert.That(board.Cards, Does.Contain(card));
        });
    }

    /// <summary>Checks that unsupported card types are rejected.</summary>
    [Test]
    public void TestCreatingCardRejectsTypeOutsideCurrentBoardTemplate()
    {
        var board = new Board(new SoftwareProjectTemplate(), this._member, "Sprint");
        var controller = new ApplicationController { CurrentMember = this._member };
        SetCurrentBoard(controller, board);

        Assert.Throws<NotSupportedException>(() => controller.CreateCard("FunCard", "Fun", string.Empty));
        Assert.That(board.Cards, Is.Empty);
    }

    /// <summary>Checks card types exposed for the active board.</summary>
    [Test]
    public void TestControllerListsOnlyActiveBoardCardTypes()
    {
        var controller = new ApplicationController();
        Assert.That(controller.AvailableCardTypes, Is.Empty);
        Assert.That(controller.BoardTemplates, Does.Contain("SoftwareProjectTemplate"));

        SetCurrentBoard(controller, new Board(new PersonalProjectTemplate(), this._member, "Home"));

        Assert.That(controller.AvailableCardTypes, Is.EquivalentTo(new[] { "FunCard", "ChoreCard" }));
    }

    /// <summary>Checks undo and redo of card creation.</summary>
    [Test]
    public void TestUndoAndRedoCardCreationRestoreBoardCards()
    {
        var board = new Board(new SoftwareProjectTemplate(), this._member, "Sprint");
        var controller = new ApplicationController { CurrentMember = this._member };
        SetCurrentBoard(controller, board);
        controller.CreateCard("BugCard", "Bug", string.Empty);
        var card = board.Cards.Single();

        controller.Undo();
        Assert.That(board.Cards, Does.Not.Contain(card));

        controller.Redo();
        Assert.That(board.Cards, Does.Contain(card));
    }

    /// <summary>Checks that board creation requires a member.</summary>
    [Test]
    public void TestControllerCreatesBoardOnlyForSignedInMember()
    {
        var controller = new ApplicationController();
        Assert.That(controller.CanCreateBoard(), Is.False);
        Assert.Throws<InvalidOperationException>(() => controller.CreateBoard("SoftwareProjectTemplate", "Sprint"));

        controller.CurrentMember = this._member;
        var board = controller.CreateBoard("SoftwareProjectTemplate", "Sprint");

        Assert.Multiple(() =>
        {
            Assert.That(controller.CanCreateBoard(), Is.True);
            Assert.That(this._member.Boards, Does.Contain(board));
            Assert.That(this._member.Boards.Count, Is.EqualTo(1));
            Assert.That(board.Owner, Is.SameAs(this._member));
        });
    }

    /// <summary>Checks rejection of an unknown board template.</summary>
    [Test]
    public void TestUnknownTemplateDoesNotAddBoardToMember()
    {
        var controller = new ApplicationController { CurrentMember = this._member };
        Assert.Throws<NotSupportedException>(() => controller.CreateBoard("Unknown", "Sprint"));
        Assert.That(this._member.Boards, Is.Empty);
    }

    /// <summary>Checks rejection of blank board names.</summary>
    /// <param name="name">Invalid board name.</param>
    [TestCase("")]
    [TestCase("   ")]
    public void TestBoardNameMustContainVisibleCharacters(string name)
    {
        var controller = new ApplicationController { CurrentMember = this._member };

        Assert.That(() => controller.CreateBoard("SoftwareProjectTemplate", name), Throws.Exception);
        Assert.That(this._member.Boards, Is.Empty);
    }

    /// <summary>Checks undo and redo of board creation.</summary>
    [Test]
    public void TestUndoAndRedoBoardCreationRestoreOwnership()
    {
        var controller = new ApplicationController { CurrentMember = this._member };
        var board = controller.CreateBoard("SoftwareProjectTemplate", "Sprint");

        controller.Undo();
        Assert.That(this._member.Boards, Does.Not.Contain(board));

        controller.Redo();
        Assert.That(this._member.Boards, Does.Contain(board));
    }

    /// <summary>Selects a board for the controller.</summary>
    /// <param name="controller">Controller under test.</param>
    /// <param name="board">Board to select.</param>
    private static void SetCurrentBoard(ApplicationController controller, Board board)
    {
        typeof(ApplicationController)
            .GetField("_currentBoard", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(controller, board);
    }
}
