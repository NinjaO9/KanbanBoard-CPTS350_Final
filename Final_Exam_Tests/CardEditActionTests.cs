// <copyright file="CardEditActionTests.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine;
using Final_Exam_Engine.CardEditDetails;
using Final_Exam_Engine.Cards;
using CardEditData = Final_Exam_Engine.CardEditDetails.CardEditDetails;

namespace Final_Exam_Tests;

/// <summary>Tests undoable edits to card content.</summary>
[TestFixture]
public class CardEditActionTests
{
    /// <summary>Checks common fields, due-date notifications, undo, and redo.</summary>
    [Test]
    public void EditCardUndoRedoRestoresCommonFields()
    {
        var owner = new Member("owner", "owner@example.com", "hash");
        var controller = new ApplicationController { CurrentMember = owner };
        var board = controller.CreateBoard("SoftwareProjectTemplate", "Sprint");
        controller.SelectBoard(board);
        var card = controller.CreateCard("BugCard", "Before", "Old description");
        var dueDate = new DateTime(2027, 1, 2);

        controller.EditCard(
            card,
            CardEditData.FromCard(card) with
        {
            Title = "After",
            Description = "New description",
            DueDate = dueDate,
        });

        Assert.Multiple(() =>
        {
            Assert.That(card.Title, Is.EqualTo("After"));
            Assert.That(card.Description, Is.EqualTo("New description"));
            Assert.That(card.DueDate, Is.EqualTo(dueDate));
            Assert.That(owner.Notifications.Any(notification => notification.Card == card && notification.Change == nameof(Card.DueDate)), Is.True);
        });

        controller.Undo();
        Assert.Multiple(() =>
        {
            Assert.That(card.Title, Is.EqualTo("Before"));
            Assert.That(card.Description, Is.EqualTo("Old description"));
            Assert.That(card.DueDate, Is.Null);
        });

        controller.Redo();
        Assert.That(card.Title, Is.EqualTo("After"));
        Assert.That(card.DueDate, Is.EqualTo(dueDate));
    }

    /// <summary>Checks bug severity and recurring card fields.</summary>
    [Test]
    public void EditCardHandlesTypeSpecificValues()
    {
        var owner = new Member("owner", "owner@example.com", "hash");
        var controller = new ApplicationController { CurrentMember = owner };
        var software = controller.CreateBoard("SoftwareProjectTemplate", "Sprint");
        controller.SelectBoard(software);
        var bug = (BugCard)controller.CreateCard("BugCard", "Bug", string.Empty);
        controller.EditCard(bug, (BugCardEditDetails)CardEditData.FromCard(bug) with { Severity = BugSeverity.Critical });
        Assert.That(bug.Severity, Is.EqualTo(BugSeverity.Critical));
        controller.Undo();
        Assert.That(bug.Severity, Is.EqualTo(BugSeverity.Medium));

        var personal = controller.CreateBoard("PersonalProjectTemplate", "Home");
        controller.SelectBoard(personal);
        var fun = (FunCard)controller.CreateCard("FunCard", "Movie", string.Empty);
        var chore = (ChoreCard)controller.CreateCard("ChoreCard", "Laundry", string.Empty);
        controller.EditCard(fun, (FunCardEditDetails)CardEditData.FromCard(fun) with { RecurrenceDays = 7 });
        controller.EditCard(chore, (ChoreCardEditDetails)CardEditData.FromCard(chore) with { RecurrenceDays = 14 });
        Assert.That(fun.RecurrenceDays, Is.EqualTo(7));
        Assert.That(chore.RecurrenceDays, Is.EqualTo(14));
        controller.Undo();
        Assert.That(chore.RecurrenceDays, Is.Null);
        controller.Redo();
        Assert.That(chore.RecurrenceDays, Is.EqualTo(14));
    }

    /// <summary>Checks replacement and restoration of feature criteria.</summary>
    [Test]
    public void EditCardRestoresFeatureCriteria()
    {
        var owner = new Member("owner", "owner@example.com", "hash");
        var controller = new ApplicationController { CurrentMember = owner };
        var board = controller.CreateBoard("SoftwareProjectTemplate", "Sprint");
        controller.SelectBoard(board);
        var feature = (FeatureCard)controller.CreateCard("FeatureCard", "Search", string.Empty, new CardDetails(AcceptanceCriteria: ["Old criterion"]));

        controller.EditCard(
            feature,
            (FeatureCardEditDetails)CardEditData.FromCard(feature) with
        {
            AcceptanceCriteria =
            [
                new AcceptanceCriterionDetails("Revised", true),
                new AcceptanceCriterionDetails("Second", false),
            ],
        });

        var changedCriteria = feature.Criteria.Select(criterion => (criterion.Text, criterion.IsChecked)).ToArray();
        Assert.That(changedCriteria, Is.EqualTo(new[] { ("Revised", true), ("Second", false) }));
        controller.Undo();
        var restoredCriteria = feature.Criteria.Select(criterion => (criterion.Text, criterion.IsChecked)).ToArray();
        Assert.That(restoredCriteria, Is.EqualTo(new[] { ("Old criterion", false) }));
        controller.Redo();
        Assert.That(feature.Criteria.Select(criterion => criterion.Text), Is.EqualTo(new[] { "Revised", "Second" }));
    }

    /// <summary>Checks completed-card and input validation before any mutation.</summary>
    [Test]
    public void EditCardRejectsDoneAndInvalidValues()
    {
        var owner = new Member("owner", "owner@example.com", "hash");
        var controller = new ApplicationController { CurrentMember = owner };
        var board = controller.CreateBoard("SoftwareProjectTemplate", "Sprint");
        controller.SelectBoard(board);
        var bug = (BugCard)controller.CreateCard("BugCard", "Before", string.Empty);

        var invalidEdit = (BugCardEditDetails)CardEditData.FromCard(bug) with
        {
            Title = "After",
            Severity = (BugSeverity)999,
        };
        Assert.That(() => controller.EditCard(bug, invalidEdit), Throws.ArgumentException);
        Assert.That(bug.Title, Is.EqualTo("Before"));

        var wrongType = new FunCardEditDetails("After", string.Empty, null, null);
        Assert.That(() => controller.EditCard(bug, wrongType), Throws.ArgumentException);
        Assert.That(bug.Title, Is.EqualTo("Before"));

        bug.Status = new CardStatus("Done");
        var completedEdit = CardEditData.FromCard(bug) with { Title = "After" };
        Assert.That(() => controller.EditCard(bug, completedEdit), Throws.InvalidOperationException);
        Assert.That(() => controller.EditCard(bug, CardEditData.FromCard(bug)), Throws.InvalidOperationException);
        Assert.That(bug.Title, Is.EqualTo("Before"));
    }

    /// <summary>Checks that an unchanged edit is not added to undo history.</summary>
    [Test]
    public void UnchangedEditDoesNotReplaceLastUndoableAction()
    {
        var owner = new Member("owner", "owner@example.com", "hash");
        var controller = new ApplicationController { CurrentMember = owner };
        var board = controller.CreateBoard("SoftwareProjectTemplate", "Sprint");
        controller.SelectBoard(board);
        var card = controller.CreateCard("BugCard", "Bug", string.Empty);

        controller.EditCard(card, CardEditData.FromCard(card));
        controller.Undo();

        Assert.That(board.Cards, Does.Not.Contain(card));
    }
}