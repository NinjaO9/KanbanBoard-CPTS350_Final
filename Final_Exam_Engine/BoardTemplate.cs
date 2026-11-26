// <copyright file="BoardTemplate.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine;

/// <summary>
/// Generic board template, each board template should inherit from this.
/// </summary>
public abstract class BoardTemplate
{
    /// <summary>
    /// Gets supported card types for this board template.
    /// </summary>
    public abstract IReadOnlyList<string> SupportedCardTypes { get; }

    /// <summary>
    /// Gets supported card statuses for this board template.
    /// </summary>
    public abstract IReadOnlyList<string> SupportedCardStatuses { get; }
}