// <copyright file="MainViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Final_Exam_Engine;
using Final_Exam_UI.Models;

namespace Final_Exam_UI.ViewModels;

/// <inheritdoc />
public partial class MainViewModel : ViewModelBase
{
    // Preserve the existing public field for callers that access it directly.
#pragma warning disable SA1307, SA1401
    /// <summary>Provides board and card operations to the view model.</summary>
    public ApplicationController AppControler;
#pragma warning restore SA1307, SA1401

    /// <summary>
    /// Initializes a new instance of the <see cref="MainViewModel"/> class.
    /// </summary>
    /// <param name="appController">Bridge between UI and Engine.</param>
    public MainViewModel(ApplicationController appController)
    {
        this.IsPaneOpen = false;
        this.MenuItems = new ObservableCollection<Button>();
        this.AppControler = appController;
        this.Boards = new ObservableCollection<Board>(appController.CurrentMember?.Boards ?? []);
        this.BoardCreation = new CreateBoardViewModel(this.AppControler);
    }

    /// <inheritdoc />
    public MainViewModel()
        : this(new ApplicationController())
    {
    } // Really weird formatting enforced by stylecop

    /// <summary>
    /// Gets or sets boolean to determine if the menu pane is open.
    /// </summary>
    [ObservableProperty]
    public partial bool IsPaneOpen { get; set; }

    /// <summary>
    /// Gets collection of selectable items in the burger menu.
    /// </summary>
    public ObservableCollection<Button> MenuItems { get; }

    /// <summary>
    /// Gets or sets the selected menu item.
    /// </summary>
    public Button SelectedMenuItem { get; set; } = null!;

    /// <summary>
    /// The currently selected board by the user (shown to UI)
    /// </summary>
    [ObservableProperty]
    public partial Board? SelectedBoard { get; set; }

    /// <summary>
    /// Gets available boards that a user has.
    /// </summary>
    public ObservableCollection<Board> Boards { get; }

    /// <summary>
    /// Gets the form to let the user make a new board.
    /// </summary>
    public CreateBoardViewModel BoardCreation { get; }

    /// <summary>
    /// Method to handle opening and closing the side panel.
    /// </summary>
    public void TogglePaneCommand() => this.IsPaneOpen = !this.IsPaneOpen;
}