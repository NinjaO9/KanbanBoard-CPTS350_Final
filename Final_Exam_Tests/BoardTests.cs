// <copyright file="BoardTests.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine;
using Final_Exam_Engine.Actions;
using Final_Exam_Engine.BoardTemplates;
using Final_Exam_Engine.Cards;

namespace Final_Exam_Tests;

/// <summary>
/// Collection of tests to test a board.
/// </summary>
[TestFixture]
public class BoardTests
{
    /// <summary>
    /// Dummy member to be used for tests.
    /// </summary>
    private Member _owner = null!;

    /// <summary>
    /// Setup method before tests are completed.
    /// </summary>
    [SetUp]
    public void SetUp() => this._owner = new Member("owner", "owner@example.com", "hash");

    /// <summary>
    /// Tests that a given board does not accept cords that does not "fit" in the board.
    /// </summary>
    [Test]
    public void TestBoardRejectsUnsupportedCardType()
    {
        var board = new Board(new SoftwareProjectTemplate(), this._owner, "Sprint");
        var wrongCard = new FunCard(this._owner, "Fun");

        Assert.Throws<NotSupportedException>(() => board.AddCard(wrongCard));
        Assert.That(board.Cards, Is.Empty);
    }

    /// <summary>
    /// Tests that a card can be added and removed from the board.
    /// </summary>
    [Test]
    public void TestBoardAddsAndRemovesCardByIdentity()
    {
        var board = new Board(new SoftwareProjectTemplate(), this._owner, "Sprint");
        var card = new BugCard(this._owner, "Bug");

        board.AddCard(card);
        Assert.That(board.Cards, Is.EqualTo(new[] { card }));
        board.RemoveCard(card.Id);
        Assert.That(board.Cards, Is.Empty);
        Assert.Throws<Exception>(() => board.RemoveCard(card.Id));
    }

    /// <summary>
    /// Tests that modifying the board by modifying its name raises the event.
    /// </summary>
    [Test]
    public void TestBoardNameChangeRaisesEvent()
    {
        var board = new Board(new PersonalProjectTemplate(), this._owner, "Before");
        var changed = new List<string?>();
        board.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        board.Name = "After";

        Assert.That(changed, Is.EqualTo(new[] { "Name" }));
    }

    /// <summary>Checks that board changes notify the owner and board members.</summary>
    [Test]
    public void TestBoardChangeNotifiesOwnerAndMembers()
    {
        var board = new Board(new SoftwareProjectTemplate(), this._owner, "Sprint");
        var member = new Member("member", "member@example.com", "hash");
        var outsider = new Member("outsider", "outsider@example.com", "hash");
        var card = new FeatureCard(this._owner, "Feature");
        board.AddMember(member);
        board.AddCard(card);
        card.AddCriterion("Ready");

        var ownerMessages = new List<string?>();
        var memberMessages = new List<string?>();
        var outsiderMessages = new List<string?>();
        this._owner.BoardNotificationReceived += (_, message) => ownerMessages.Add(message);
        member.BoardNotificationReceived += (_, message) => memberMessages.Add(message);
        outsider.BoardNotificationReceived += (_, message) => outsiderMessages.Add(message);

        new CheckCriterionAction(board, card, 0, true, this._owner).Execute();

        const string expected = "owner: Updated acceptance criterion on 'Feature'";
        Assert.Multiple(() =>
        {
            Assert.That(ownerMessages, Is.EqualTo(new[] { expected }));
            Assert.That(memberMessages, Is.EqualTo(new[] { expected }));
            Assert.That(outsiderMessages, Is.Empty);
        });
    }

    /// <summary>
    /// Tests that a board under the personal project template does not enforce a capacity.
    /// </summary>
    [Test]
    public void PersonalBoardDoesNotEnforceCapacity()
    {
        var template = new PersonalProjectTemplate();
        Assert.That(template.EnforcesCapacity, Is.False);
    }
}