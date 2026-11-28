// <copyright file="BugSeverity.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine.Cards;

/// <summary>
/// Severity of a bug card.
/// (Dev note: I don't like how style cop enforced documentation for enum...)
/// </summary>
public enum BugSeverity
{
    /// <summary>
    /// Low severity bug.
    /// </summary>
    Low,

    /// <summary>
    /// Medium severity bug.
    /// </summary>
    Medium,

    /// <summary>
    /// High severity bug.
    /// </summary>
    High,

    /// <summary>
    /// Critical severity bug.
    /// </summary>
    Critical,
}
