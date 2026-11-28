// <copyright file="CardTests.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine;
using Final_Exam_Engine.Cards;

namespace Final_Exam_Tests;

/// <summary>
/// Test Suite for Cards (Handles all card types made as a part of final.)
/// </summary>
[TestFixture]
public class CardTests
{
    /// <summary>
    /// Dummy creator for tests to use.
    /// </summary>
    private Member _creator = null!;

    /// <summary>
    /// Setup to be done before running a test.
    /// </summary>
    [SetUp]
    public void SetUp() => this._creator = new Member("creator", "creator@example.com", "hash");

    /// <summary>
    /// Tests to make sure changes or the creation of a new card, does not affect another card.
    /// </summary>
    [Test]
    public void TestNewCardKeepsItsInformationAndHasUniqueIdentity()
    {
        var first = new FeatureCard(this._creator, "Feature", "Description");
        var second = new FeatureCard(this._creator, "Feature", "Description");

        Assert.Multiple(() =>
        {
            Assert.That(first.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(first.Id, Is.Not.EqualTo(second.Id));
            Assert.That(first.Creator, Is.SameAs(this._creator));
            Assert.That(first.Title, Is.EqualTo("Feature"));
            Assert.That(first.Description, Is.EqualTo("Description"));
            Assert.That(first.Assignee, Is.Null);
            Assert.That(first.Dependencies, Is.Empty);
        });
    }

    /// <summary>
    /// Tests that changing a card's property actually raises the PropertyChanged event.
    /// </summary>
    [Test]
    public void TestChangingCardFieldsRaisesTheirPropertyChangedEvents()
    {
        var card = new ChoreCard(this._creator, "Before");
        var changed = new List<string?>();
        card.PropertyChanged += (_, args) => changed.Add(args.PropertyName);
        var due = new DateTime(2027, 1, 2);

        card.Title = "After";
        card.Description = "Details";
        card.DueDate = due;
        card.Assignee = this._creator;
        card.Status = new CardStatus("Assigned");
        card.Title = "After";

        Assert.That(changed, Is.EquivalentTo(new[] { "Title", "Description", "DueDate", "Assignee", "Status" }));
    }

    /// <summary>
    /// Tests the <see cref="BugCard"/> to ensure that verification is actually needed before completing the card.
    /// </summary>
    [Test]
    public void TestBugRequiresVerificationBeforeCompletion()
    {
        var card = new BugCard(this._creator, "Bug");
        var changed = new List<string?>();
        card.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        Assert.That(card.CanComplete(), Is.False);
        card.Verify(this._creator);

        Assert.Multiple(() =>
        {
            Assert.That(card.Verifier, Is.SameAs(this._creator));
            Assert.That(card.CanComplete(), Is.True);
            Assert.That(changed, Does.Contain("Verifier"));
        });

        card.Verifier = null;
        Assert.That(card.CanComplete(), Is.False);
    }

    /// <summary>
    /// Tests the <see cref="FeatureCard"/> to ensure that the criteria needs to actually be needed before completing the card.
    /// </summary>
    [Test]
    public void TestFeatureRequiresCompletedCriteriaBeforeCompletion()
    {
        var card = new FeatureCard(this._creator, "Feature");
        Assert.That(card.CanComplete(), Is.False);

        card.AddCriterion("Works as requested");
        card.SetCriterionChecked(0, true);

        Assert.That(card.CanComplete(), Is.True);
    }

    /// <summary>
    /// Tests that a given card type properly counts for capacity.
    /// </summary>
    /// <param name="cardType">Type of the card to test.</param>
    /// <param name="expectedValue">Constraint that is expected to be true.</param>
    [TestCase(typeof(ChoreCard), false)]
    [TestCase(typeof(FunCard), false)]
    [TestCase(typeof(BugCard), true)]
    [TestCase(typeof(FeatureCard), true)]
    public void TestCardTypeCorrectlyCountsForCapacity(Type cardType, bool expectedValue)
    {
        var card = (Card)Activator.CreateInstance(cardType, this._creator, "Test", "Desc")!;
        Assert.That(card.CountsForCapacity, Is.EqualTo(expectedValue));
    }

    /// <summary>
    /// Tests that a done card can no longer be edited.
    /// </summary>
    [Test]
    public void TestDoneCardCannotBeEdited()
    {
        var card = new FeatureCard(this._creator, "Before") { Status = new CardStatus("Done") };

        Assert.Throws<InvalidOperationException>(() => card.Title = "After");
        Assert.That(card.Title, Is.EqualTo("Before"));
    }
}