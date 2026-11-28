// <copyright file="CardDetails.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine;

/// <summary>
/// Optional fields supplied when a card is created.
/// </summary>
/// <param name="Severity">Severity of the bug.</param>
/// <param name="AcceptanceCriteria">Criteria needed to complete this card.</param>
/// <param name="RecurrenceDays">Days that this card recurrs on.</param>
/// <param name="DueDate">Date that this card is due on.</param>
public record CardDetails(BugSeverity? Severity = null, IReadOnlyList<string>? AcceptanceCriteria = null, int? RecurrenceDays = null, DateTime? DueDate = null);
