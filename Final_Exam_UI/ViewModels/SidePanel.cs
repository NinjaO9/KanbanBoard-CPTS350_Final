// <copyright file="SidePanel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_UI.ViewModels;

/// <summary>
/// Sorts content that is being shown on the little side panel.
/// </summary>
public enum SidePanel
{
    /// <summary>
    /// No panel.
    /// </summary>
    None,

    /// <summary>
    /// Create a new board.
    /// </summary>
    CreateBoard,

    /// <summary>
    /// Create a new card.
    /// </summary>
    CreateCard,

    /// <summary>
    /// View details of a card.
    /// </summary>
    CardDetails,

    /// <summary>
    /// Manages members of a board.
    /// </summary>
    ManageMembers,

    /// <summary>
    /// Account switcher.
    /// </summary>
    SwitchAccount,

    /// <summary>
    /// Notifications from watched cards.
    /// </summary>
    Notifications,

    /// <summary>
    /// Board activity history.
    /// </summary>
    BoardHistory,
}