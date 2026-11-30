// <copyright file="BoardHistoryEntry.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine;

/// <summary>One activity announced on a board.</summary>
/// <param name="Message">Actor and activity description.</param>
/// <param name="At">Time of the activity.</param>
public record BoardHistoryEntry(string Message, DateTimeOffset At);
