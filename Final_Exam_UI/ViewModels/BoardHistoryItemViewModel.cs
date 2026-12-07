// <copyright file="BoardHistoryItemViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine;

namespace Final_Exam_UI.ViewModels;

/// <summary>
/// Display values for one board activity.
/// </summary>
public class BoardHistoryItemViewModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BoardHistoryItemViewModel"/> class.
    /// </summary>
    /// <param name="entry">Board activity to display.</param>
    public BoardHistoryItemViewModel(BoardHistoryEntry entry)
    {
        this.Message = entry.Message;
        this.At = entry.At.ToLocalTime().ToString("g");
    }

    /// <summary>
    /// Gets the actor and activity description.
    /// </summary>
    public string Message { get; }

    /// <summary>
    /// Gets the local activity time.
    /// </summary>
    public string At { get; }
}