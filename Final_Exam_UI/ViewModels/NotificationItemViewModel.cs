// <copyright file="NotificationItemViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine;
using Final_Exam_Engine.Cards;

namespace Final_Exam_UI.ViewModels;

/// <summary>
/// Display values for a watched card notification.
/// </summary>
public class NotificationItemViewModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotificationItemViewModel"/> class.
    /// </summary>
    /// <param name="notification">Notification to display.</param>
    public NotificationItemViewModel(CardNotification notification)
    {
        this.CardTitle = notification.Card.Title;
        this.Change = notification.Change switch
        {
            nameof(Card.Status) => "Status changed",
            nameof(Card.Assignee) => "Assignee changed",
            nameof(Card.DueDate) => "Due date changed",
            nameof(Card.IsWaiting) => "Card is no longer waiting",
            _ => notification.Change,
        };
        this.At = notification.At.ToLocalTime().ToString("g");
    }

    /// <summary>
    /// Gets the card title.
    /// </summary>
    public string CardTitle { get; }

    /// <summary>
    /// Gets a readable description of the change.
    /// </summary>
    public string Change { get; }

    /// <summary>
    /// Gets the local notification time.
    /// </summary>
    public string At { get; }
}