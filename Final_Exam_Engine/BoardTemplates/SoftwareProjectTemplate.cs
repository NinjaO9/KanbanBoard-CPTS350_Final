// <copyright file="SoftwareProjectTemplate.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine.BoardTemplates;

/// <summary>
/// Board template for a software project.
/// </summary>
public class SoftwareProjectTemplate : BoardTemplate
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SoftwareProjectTemplate"/> class.
    /// </summary>
    public SoftwareProjectTemplate()
    {
        this.SupportedCardTypes = new List<Type>
        {
        };

        this.SupportedBoardStatuses = new List<BoardStatus>
        {
            new BoardStatus("Backlog"),
            new BoardStatus("Assigned"),
            new BoardStatus("In Progress"),
            new BoardStatus("Review"),
            new BoardStatus("Done"),
        };
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Type> SupportedCardTypes { get; }

    /// <inheritdoc/>
    public override IReadOnlyList<BoardStatus> SupportedBoardStatuses { get; }
}