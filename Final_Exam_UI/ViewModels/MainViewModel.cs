// <copyright file="MainViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Final_Exam_Engine;
using Button = Final_Exam_UI.Models.Button;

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
    /// Gets or sets a value indicating whether gets or sets boolean to determine if the menu pane is open.
    /// </summary>
    public bool IsPaneOpen
    {
        get
        {
            return this.ActivePanel == SidePanel.CreateBoard;
        }

        set
        {
            if (!value)
            {
                this.ActivePanel = SidePanel.None;
            }
        }
    }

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

    /// <summary>Gets the pane layout used for the active panel.</summary>
    public SplitViewDisplayMode PaneDisplayMode => this.IsEditingCard ? SplitViewDisplayMode.Inline : SplitViewDisplayMode.Overlay;

    /// <summary>
    /// Gets the form to let the user make a new board.
    /// </summary>
    public CreateBoardViewModel BoardCreation { get; }

    /// <summary>
    /// Gets a value indicating whether the board form is active.
    /// </summary>
    public bool IsCreatingBoard => this.ActivePanel == SidePanel.CreateBoard;

    /// <summary>
    /// Gets a value indicating whether the card form is active.
    /// </summary>
    public bool IsCreatingCard => this.ActivePanel == SidePanel.CreateCard;

    /// <summary>
    /// Gets a value indicating whether card details are active.
    /// </summary>
    public bool IsEditingCard => this.ActivePanel == SidePanel.CardDetails;

    /// <summary>
    /// Gets a value indicating whether member management is active.
    /// </summary>
    public bool IsManagingMembers => this.ActivePanel == SidePanel.ManageMembers;

    /// <summary>
    /// Gets a value indicating whether the account switcher is active.
    /// </summary>
    public bool IsSwitchingAccount => this.ActivePanel == SidePanel.SwitchAccount;

    /// <summary>
    /// Gets a value indicating whether notifications are active.
    /// </summary>
    public bool IsViewingNotifications => this.ActivePanel == SidePanel.Notifications;

    /// <summary>
    /// Gets a value indicating whether board history is active.
    /// </summary>
    public bool IsViewingBoardHistory => this.ActivePanel == SidePanel.BoardHistory;

    /// <summary>
    /// Stores index value of the active panel to display.
    /// </summary>
    [ObservableProperty]
    private partial SidePanel ActivePanel { get; set; }

    /// <summary>
    /// Method to handle opening and closing the side panel.
    /// </summary>
    public void TogglePaneCommand() => this.IsPaneOpen = !this.IsPaneOpen;

    /// <summary>
    /// Closes the active side panel.
    /// </summary>
    [RelayCommand]
    public void ClosePane() => this.ActivePanel = SidePanel.None;

    /// <summary>
    /// Opens the new board form.
    /// </summary>
    [RelayCommand]
    public void OpenCreateBoard()
    {
        this.BoardCreation.Reset();
        this.ActivePanel = SidePanel.CreateBoard;
    }

    /// <summary>
    /// Creates a board from the values from input.
    /// </summary>
    [RelayCommand]
    public void CreateBoard()
    {
        var board = this.BoardCreation.TryCreateBoard();
        if (board != null)
        {
            this.Boards.Add(board);
            this.SelectedBoard = board;
            this.ClosePane();
            this.BoardCreation.Reset();
        }
    }

    partial void OnActivePanelChanged(SidePanel value)
    {
        this.OnPropertyChanged(nameof(this.IsPaneOpen));
        this.OnPropertyChanged(nameof(this.PaneDisplayMode));
        this.OnPropertyChanged(nameof(this.IsCreatingBoard));
        this.OnPropertyChanged(nameof(this.IsCreatingCard));
        this.OnPropertyChanged(nameof(this.IsEditingCard));
        this.OnPropertyChanged(nameof(this.IsManagingMembers));
        this.OnPropertyChanged(nameof(this.IsSwitchingAccount));
        this.OnPropertyChanged(nameof(this.IsViewingNotifications));
        this.OnPropertyChanged(nameof(this.IsViewingBoardHistory));
    }

    /// <summary>
    /// Closes the new board form.
    /// </summary>
    [RelayCommand]
    public void CancelCreateBoard()
    {
        this.ClosePane();
    }
}