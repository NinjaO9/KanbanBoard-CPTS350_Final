// <copyright file="PersonalProjectTemplate.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine.BoardTemplates;

/// <summary>
/// Board template for a personal project.
/// </summary>
public class PersonalProjectTemplate : BoardTemplate
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PersonalProjectTemplate"/> class.
    /// </summary>
    public PersonalProjectTemplate()
    {
        this.SupportedCardTypes = new List<Type>
        {
            typeof(FunCard),
            typeof(ChoreCard),
        };

        this.SupportedBoardStatuses = new List<CardStatus>
        {
            new CardStatus("To Do"),
            new CardStatus("In Progress"),
            new CardStatus("Done"),
        };
    }

    /// <inheritdoc/>
    public override bool EnforcesCapacity { get; } = false;

    /// <inheritdoc/>
    public override IReadOnlyList<Type> SupportedCardTypes { get; }

    /// <inheritdoc/>
    public override IReadOnlyList<CardStatus> SupportedBoardStatuses { get; }

    /// <inheritdoc/>
    public override void HandleCardChange(object? sender, EventArgs args)
    {
        return; // nothing needs to happen here.
    }
}