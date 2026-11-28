// <copyright file="MemberTests.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Reflection;
using Final_Exam_Engine;
using Final_Exam_Engine.BoardTemplates;
using Final_Exam_Engine.Cards;

namespace Final_Exam_Tests;

/// <summary>
/// Test suite for member functionality.
/// </summary>
[TestFixture]
public class MemberTests
{
    /// <summary>
    /// Dummy member.
    /// </summary>
    private Member _member = null!;

    /// <summary>
    /// Dummy creator.
    /// </summary>
    private Member _creator = null!;

    /// <summary>
    /// Setup for test methods.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        this._member = new Member("member", "member@example.com", "hash", capacity: 1);
        this._creator = new Member("creator", "creator@example.com", "hash");
    }

    /// <summary>
    /// Tests that assignment tracks cards independently of active-status capacity.
    /// </summary>
    [Test]
    public void TestAssigningCardTracksItBeforeCapacityIsUsed()
    {
        var first = new BugCard(this._creator, "First");
        var second = new BugCard(this._creator, "Second");

        this._member.AssignCard(first);

        Assert.That(this._member.AssignedCards, Is.EqualTo(new[] { first }));
        this._member.AssignCard(second);
        Assert.That(this._member.AssignedCards, Has.Count.EqualTo(2));
    }

    /// <summary>
    /// Tests that removing an assigned card updates assignment bookkeeping.
    /// </summary>
    [Test]
    public void TestRemovingAssignedCardRestoresCapacity()
    {
        var first = new BugCard(this._creator, "First");
        var second = new BugCard(this._creator, "Second");
        this._member.AssignCard(first);

        this._member.RemoveCard(first);
        this._member.AssignCard(second);

        Assert.That(this._member.AssignedCards, Is.EqualTo(new[] { second }));
        Assert.Throws<InvalidOperationException>(() => this._member.RemoveCard(first));
    }

    /// <summary>
    /// Tests that a personal card can be assigned alongside a software card.
    /// </summary>
    [Test]
    public void TestPersonalCardCanBeAssignedAlongsideSoftwareCard()
    {
        this._member.AssignCard(new BugCard(this._creator, "Bug"));
        var chore = new ChoreCard(this._creator, "Chore");

        Assert.DoesNotThrow(() => this._member.AssignCard(chore));
        Assert.That(this._member.AssignedCards, Does.Contain(chore));
    }

    /// <summary>
    /// Tests that assigning the same card twice does not consume two slots.
    /// </summary>
    [Test]
    public void TestAssigningSameCardTwiceDoesNotConsumeTwoSlots()
    {
        var card = new BugCard(this._creator, "Bug");

        this._member.AssignCard(card);

        Assert.Throws<InvalidOperationException>(() => this._member.AssignCard(card));
        Assert.That(this._member.AssignedCards, Is.EqualTo(new[] { card }));
    }

    /// <summary>
    /// Test that assinging a card in the Software board advances it to assigned.
    /// </summary>
    [Test]
    public void TestAssignmentSetsAssigneeAndAdvancesSoftwareBacklogCard()
    {
        var board = new Board(new SoftwareProjectTemplate(), this._creator, "Sprint");
        var card = new BugCard(this._creator, "Bug") { Status = new CardStatus("Backlog") };
        board.AddCard(card);
        board.AddMember(this._member);

        board.AssignCard(card, this._member, this._creator);

        Assert.Multiple(() =>
        {
            Assert.That(card.Assignee, Is.SameAs(this._member));
            Assert.That(card.Status, Is.EqualTo(new CardStatus("Assigned")));
        });
    }

    /// <summary>
    /// Test that watching a card can still be modified and triggers event changes.
    /// </summary>
    [Test]
    public void TestWatchingCardAllowsFutureChanges()
    {
        var card = new BugCard(this._creator, "Before");
        var notifications = new List<(Card Card, string? Property)>();
        this._member.CardNotificationReceived += (changedCard, property) => notifications.Add((changedCard, property));
        this._member.WatchCard(card);

        Assert.DoesNotThrow(() => card.Title = "After");
        Assert.Multiple(() =>
        {
            Assert.That(card.Title, Is.EqualTo("After"));
            Assert.That(notifications, Is.EqualTo(new[] { ((Card)card, (string?)"Title") }));
        });
    }

    /// <summary>
    /// Tests that a member stopping watching a card does not affect the card.
    /// </summary>
    [Test]
    public void TestStoppingWatchAllowsFutureChanges()
    {
        var card = new BugCard(this._creator, "Before");
        var notifications = new List<Card>();
        this._member.CardNotificationReceived += (changedCard, _) => notifications.Add(changedCard);
        this._member.WatchCard(card);
        this._member.UnwatchCard(card);

        Assert.DoesNotThrow(() => card.Title = "After");
        Assert.That(notifications, Is.Empty);
    }

    /// <summary>
    /// Tests that a repeated watch attempt does not cause multiple subscriptions.
    /// </summary>
    [Test]
    public void TestRepeatedWatchDoesNotAddDuplicateSubscriptions()
    {
        var card = new BugCard(this._creator, "Bug");

        this._member.WatchCard(card);
        this._member.WatchCard(card);

        var handlers = (Delegate?)typeof(Card)
            .GetField("PropertyChanged", BindingFlags.Instance | BindingFlags.NonPublic)!
            .GetValue(card);
        Assert.That(handlers!.GetInvocationList().Count(handler => ReferenceEquals(handler.Target, this._member)), Is.EqualTo(1));
    }

    /// <summary>
    /// Tests that a card that has been assigned cannot be unwatched.
    /// </summary>
    [Test]
    public void TestAssignedCardCannotBeUnwatched()
    {
        var card = new BugCard(this._creator, "Bug");
        this._member.AssignCard(card);

        Assert.Throws<InvalidOperationException>(() => this._member.UnwatchCard(card));
    }

    /// <summary>
    /// Tests that a member can add and remove boards from themselves.
    /// </summary>
    [Test]
    public void TestMemberCanAddAndRemoveBoard()
    {
        var board = new Board(new PersonalProjectTemplate(), this._member, "Home");

        this._member.AddBoard(board);
        Assert.That(this._member.Boards, Does.Contain(board));
        this._member.RemoveBoard(board);
        Assert.That(this._member.Boards, Is.Empty);
    }
}