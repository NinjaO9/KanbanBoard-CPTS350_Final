// <copyright file="BoardFactoryTests.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine;
using Final_Exam_Engine.BoardTemplates;

namespace Final_Exam_Tests;

/// <summary>
/// Test suite for testing the board factory.
/// </summary>
[TestFixture]
public class BoardFactoryTests
{
    /// <summary>
    /// Dummy member for the tests.
    /// </summary>
    private Member _owner = null!;

    /// <summary>
    /// Setup before any running tests.
    /// </summary>
    [SetUp]
    public void SetUp() => this._owner = new Member("owner", "owner@example.com", "hash");

    /// <summary>
    /// Tests that the factory correctly creates a board that uses the correct template.
    /// </summary>
    /// <param name="templateName">Template to use.</param>
    /// <param name="templateType">Actual type of template.</param>
    [TestCase("SoftwareProjectTemplate", typeof(SoftwareProjectTemplate))]
    [TestCase("PersonalProjectTemplate", typeof(PersonalProjectTemplate))]
    public void TestFactoryCreatesRequestedTemplateWithNameAndOwner(string templateName, Type templateType)
    {
        var factory = new BoardFactory();
        var board = factory.CreateBoard(templateName, this._owner, "Sprint");

        Assert.Multiple(() =>
        {
            Assert.That(board.Name, Is.EqualTo("Sprint"));
            Assert.That(board.Owner, Is.SameAs(this._owner));
            Assert.That(factory.IsSupported(templateName), Is.True);
            Assert.That(factory.GetAvailableBoardTypes(), Does.Contain(templateName));
            Assert.That(templateType.IsSubclassOf(typeof(BoardTemplate)), Is.True);
        });
    }

    /// <summary>
    /// Tests that a factory fails to make an unsupported template.
    /// </summary>
    [Test]
    public void TestFactoryRejectsUnknownTemplate()
    {
        var factory = new BoardFactory();
        Assert.Multiple(() =>
        {
            Assert.That(factory.IsSupported("Unknown"), Is.False);
            Assert.Throws<NotSupportedException>(() => factory.CreateBoard("Unknown", this._owner, "Sprint"));
        });
    }
}
