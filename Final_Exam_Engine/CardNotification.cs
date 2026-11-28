// <copyright file="CardNotification.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine;

/// <summary>
/// One notification delivered to a card watcher.
/// </summary>
/// <param name="Card">Card that changed.</param>
/// <param name="Change">Description of the change.</param>
/// <param name="At">Time of the change.</param>
public record CardNotification(Card Card, string Change, DateTimeOffset At);
