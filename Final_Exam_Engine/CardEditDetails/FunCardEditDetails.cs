// <copyright file="FunCardEditDetails.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine.CardEditDetails;

/// <summary>Editable content of a fun card.</summary>
/// <param name="Title">Card title.</param>
/// <param name="Description">Card description.</param>
/// <param name="DueDate">Optional due date.</param>
/// <param name="RecurrenceDays">Optional recurrence in days.</param>
public sealed record FunCardEditDetails(string Title, string Description, DateTime? DueDate, int? RecurrenceDays) : CardEditDetails(Title, Description, DueDate);