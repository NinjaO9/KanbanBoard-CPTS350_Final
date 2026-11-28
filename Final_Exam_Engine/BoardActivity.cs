// <copyright file="BoardActivity.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine;

/// <summary>
/// One recorded change to a board.
/// </summary>
/// <param name="Actor">Member that caused the change.</param>
/// <param name="At">Time the change happened.</param>
/// <param name="Description">Description of the activity.</param>
public record BoardActivity(Member Actor, DateTimeOffset At, string Description);
