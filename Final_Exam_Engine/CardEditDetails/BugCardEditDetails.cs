// <copyright file="BugCardEditDetails.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine.CardEditDetails;

/// <summary>Editable content of a bug.</summary>
/// <param name="Title">Card title.</param>
/// <param name="Description">Card description.</param>
/// <param name="DueDate">Optional due date.</param>
/// <param name="Severity">Bug severity.</param>
public sealed record BugCardEditDetails(string Title, string Description, DateTime? DueDate, BugSeverity Severity) : CardEditDetails(Title, Description, DueDate);