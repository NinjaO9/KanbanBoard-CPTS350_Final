// <copyright file="CardFactoryTests.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine;
using Final_Exam_Engine.Cards;

namespace Final_Exam_Tests;

/// <summary>
/// Test suite for testing the card factory.
/// </summary>
[TestFixture]
public class CardFactoryTests
{
    /// <summary>
    /// Dummy member for tests.
    /// </summary>
    private Member _creator = null!;

    /// <summary>
    /// Setup before any tests are ran.
    /// </summary>
    [SetUp]
    public void SetUp() => this._creator = new Member("creator", "creator@example.com", "hash");

    /// <summary>
    /// Tests that the factory properly creates a card.
    /// </summary>
    /// <param name="name">Type name of the card to be created.</param>
    /// <param name="expectedType">Expected type of the card.</param>
    [TestCase("BugCard", typeof(BugCard))]
    [TestCase("FeatureCard", typeof(FeatureCard))]
    [TestCase("FunCard", typeof(FunCard))]
    [TestCase("ChoreCard", typeof(ChoreCard))]
    public void TestFactoryCreatesCardWithProvidedInformation(string name, Type expectedType)
    {
        var factory = new CardFactory();
        var card = factory.CreateCard(name, this._creator, "Title", "Details");

        Assert.Multiple(() =>
        {
            Assert.That(card.GetType(), Is.EqualTo(expectedType));
            Assert.That(card.Creator, Is.SameAs(this._creator));
            Assert.That(card.Title, Is.EqualTo("Title"));
            Assert.That(card.Description, Is.EqualTo("Details"));
            Assert.That(factory.IsSupported(name), Is.True);
            Assert.That(factory.GetAvailableCardTypes(), Does.Contain(name));
        });
    }

    /// <summary>
    /// Tests that unsupported cards throw an exception.
    /// </summary>
    [Test]
    public void TestFactoryRejectsUnknownCardType()
    {
        var factory = new CardFactory();
        Assert.Multiple(() =>
        {
            Assert.That(factory.IsSupported("Unknown"), Is.False);
            Assert.Throws<NotSupportedException>(() => factory.CreateCard("Unknown", this._creator, "Title"));
        });
    }
}
