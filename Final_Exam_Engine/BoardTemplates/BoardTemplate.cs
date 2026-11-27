// <copyright file="BoardTemplate.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine.BoardTemplates;

/// <summary>
/// Generic board template, each board template should inherit from this.
/// </summary>
public abstract class BoardTemplate
{
    /// <summary>
    /// Gets supported card types for this board template.
    /// </summary>
    public abstract IReadOnlyList<Type> SupportedCardTypes { get; }

    /// <summary>
    /// Gets supported card statuses for this board template.
    /// </summary>
    public abstract IReadOnlyList<CardStatus> SupportedBoardStatuses { get; }

    /// <summary>
    /// Gets a value indicating whether simple status check to see if additional members are allowed for this template.
    /// </summary>
    public virtual bool AllowsAdditionalMembers => true;

    /// <summary>
    /// Gets a value indicating whether simple status check to see if the template enforces a capacity.
    /// </summary>
    public virtual bool EnforcesCapacity => true;

    /// <summary>
    /// This template's special reaction to when a card changes.
    /// </summary>
    /// <param name="sender">The sender of the change.</param>
    /// <param name="args">Arguments of the change.</param>
    public abstract void HandleCardChange(object? sender, EventArgs args);
}