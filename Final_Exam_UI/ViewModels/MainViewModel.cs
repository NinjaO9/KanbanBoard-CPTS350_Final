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
using Final_Exam_Engine.Cards;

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
        this.AppControler = appController;
        this.Boards = new ObservableCollection<Board>(appController.CurrentMember?.Boards ?? []);
        this.BoardCreation = new CreateBoardViewModel(this.AppControler);
        this.CardCreation = new CreateCardViewModel(this.AppControler);
        this.MemberManagement = new ManageMembersViewModel(this.AppControler);
        this.AccountSwitcher = new SwitchAccountViewModel(this.AppControler);
        this.NotificationCenter = new NotificationsViewModel(this.AppControler.CurrentMember);
        this.BoardHistory = new BoardHistoryViewModel();
        this.BoardColumns = [];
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
            return this.ActivePanel != SidePanel.None;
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
    /// The currently selected board by the user (shown to UI)
    /// </summary>
    [ObservableProperty]
    public partial Board? SelectedBoard { get; set; }

    /// <summary>
    /// Gets or sets the card shown in the details pane.
    /// </summary>
    [ObservableProperty]
    public partial Card? SelectedCard { get; set; }

    /// <summary>
    /// Gets or sets the member chosen as the card's assignee.
    /// </summary>
    [ObservableProperty]
    public partial Member? SelectedAssignee { get; set; }

    /// <summary>
    /// Gets or sets the destination chosen for the selected card.
    /// </summary>
    [ObservableProperty]
    public partial CardStatus? SelectedMoveTarget { get; set; }

    /// <summary>
    /// Gets or sets an error from assigning the selected card.
    /// </summary>
    [ObservableProperty]
    public partial string CardActionError { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an error from an undo or redo attempt.
    /// </summary>
    [ObservableProperty]
    public partial string HistoryActionError { get; set; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether an undo or redo error is visible.
    /// </summary>
    public bool HasHistoryActionError => this.HistoryActionError.Length > 0;

    /// <summary>
    /// Gets or sets the editor for the selected card.
    /// </summary>
    [ObservableProperty]
    public partial CardEditorViewModel? CardEditor { get; set; }

    /// <summary>
    /// Gets the members eligible to receive a card on the selected board.
    /// </summary>
    public IReadOnlyList<Member> AvailableAssignees => this.SelectedBoard is null ? [] : this.SelectedBoard.Members.Prepend(this.SelectedBoard.Owner).ToArray();

    /// <summary>
    /// Gets a value indicating whether the current account owns the selected board.
    /// </summary>
    public bool CanManageMembers => this.SelectedBoard is not null && this.SelectedBoard.Owner == this.AppControler.CurrentMember;

    /// <summary>
    /// Gets a value indicating whether the current account can view the selected board's history.
    /// </summary>
    public bool CanViewBoardHistory => this.SelectedBoard is not null && this.SelectedBoard.Owner == this.AppControler.CurrentMember;

    /// <summary>
    /// Gets the name of the selected card's current assignee.
    /// </summary>
    public string CurrentAssigneeName => this.SelectedCard?.Assignee?.Username ?? "Unassigned";

    /// <summary>
    /// Gets a value indicating whether the selected card may be assigned.
    /// </summary>
    public bool CanAssignSelectedCard => this.SelectedCard is not null && this.SelectedCard.Status?.Status != "Done";

    /// <summary>
    /// Gets a value indicating whether an assignee has been chosen for the selected card.
    /// </summary>
    public bool CanSubmitAssignment => this.CanAssignSelectedCard && this.SelectedAssignee is not null;

    /// <summary>
    /// Gets statuses the selected card may move to by path order.
    /// </summary>
    public IReadOnlyList<CardStatus> MoveTargets
    {
        get
        {
            if (this.SelectedBoard is null || this.SelectedCard is null)
            {
                return [];
            }

            var path = this.SelectedBoard.GetCardStatusPath(this.SelectedCard);
            var currentIndex = path.ToList().IndexOf(this.SelectedCard.Status!);
            if (currentIndex < 0)
            {
                return [];
            }

            return path.Where((_, index) => index < currentIndex || index == currentIndex + 1).ToArray();
        }
    }

    /// <summary>
    /// Gets a value indicating whether a move destination has been chosen.
    /// </summary>
    public bool CanSubmitMove => this.SelectedMoveTarget is not null && this.MoveTargets.Contains(this.SelectedMoveTarget);

    /// <summary>
    /// Gets a value indicating whether the selected card is a bug.
    /// </summary>
    public bool IsSelectedBug => this.SelectedCard is BugCard;

    /// <summary>
    /// Gets the selected bug's verifier or an unverified label.
    /// </summary>
    public string SelectedBugVerifierName => (this.SelectedCard as BugCard)?.Verifier?.Username ?? "Not verified";

    /// <summary>
    /// Gets a value indicating whether the current member is the bug's assignee.
    /// </summary>
    public bool IsVerifierAssignee => this.SelectedCard is BugCard bug && bug.Assignee == this.AppControler.CurrentMember;

    /// <summary>
    /// Gets a value indicating whether the current member may verify the selected bug.
    /// </summary>
    public bool CanVerifySelectedBug => this.SelectedCard is BugCard bug &&
        bug.Status?.Status != "Done" &&
        this.AppControler.CurrentMember is { } member &&
        member != bug.Assignee &&
        member != bug.Verifier;

    /// <summary>
    /// Gets a value indicating whether the current account watches the selected card.
    /// </summary>
    public bool IsWatchingSelectedCard => this.SelectedCard is not null && this.AppControler.CurrentMember?.IsSubscribedTo(this.SelectedCard) == true;

    /// <summary>
    /// Gets a value indicating whether the current account can watch the selected card.
    /// </summary>
    public bool CanWatchSelectedCard => this.SelectedCard is not null && this.AppControler.CurrentMember is not null && !this.IsWatchingSelectedCard;

    /// <summary>
    /// Gets a value indicating whether the current account can stop watching the selected card.
    /// </summary>
    public bool CanStopWatchingSelectedCard => this.IsWatchingSelectedCard && this.SelectedCard?.Assignee != this.AppControler.CurrentMember;

    /// <summary>
    /// Gets a value indicating whether a board is selected for display.
    /// </summary>
    public bool HasActiveBoard => this.SelectedBoard is not null;

    /// <summary>
    /// Gets available boards that a user has.
    /// </summary>
    public ObservableCollection<Board> Boards { get; }

    /// <summary>
    /// Gets the pane layout used for the active panel.
    /// </summary>
    public SplitViewDisplayMode PaneDisplayMode => this.IsEditingCard ? SplitViewDisplayMode.Inline : SplitViewDisplayMode.Overlay;

    /// <summary>
    /// Gets the current account name.
    /// </summary>
    public string CurrentAccountName => this.AppControler.CurrentMember?.Username ?? string.Empty;

    /// <summary>
    /// Gets the form to let the user make a new board.
    /// </summary>
    public CreateBoardViewModel BoardCreation { get; }

    /// <summary>
    /// Gets the form for creating a card on the selected board.
    /// </summary>
    public CreateCardViewModel CardCreation { get; }

    /// <summary>
    /// Gets the selected board's member management form.
    /// </summary>
    public ManageMembersViewModel MemberManagement { get; }

    /// <summary>
    /// Gets the form for choosing another demo account.
    /// </summary>
    public SwitchAccountViewModel AccountSwitcher { get; }

    /// <summary>
    /// Gets notifications for the active account's watched cards.
    /// </summary>
    public NotificationsViewModel NotificationCenter { get; }

    /// <summary>
    /// Gets activity recorded for the selected board's owner.
    /// </summary>
    public BoardHistoryViewModel BoardHistory { get; }

    /// <summary>
    /// Gets columns for the selected board.
    /// </summary>
    public ObservableCollection<BoardColumnViewModel> BoardColumns { get; }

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

    /// <summary>
    /// Closes the new board form.
    /// </summary>
    [RelayCommand]
    public void CancelCreateBoard()
    {
        this.ClosePane();
    }

    /// <summary>
    /// Opens the new card form for the selected board.
    /// </summary>
    [RelayCommand]
    public void OpenCreateCard()
    {
        if (this.SelectedBoard is null)
        {
            return;
        }

        this.CardCreation.Reset();
        this.ActivePanel = SidePanel.CreateCard;
    }

    /// <summary>
    /// Creates a card from the new card form.
    /// </summary>
    [RelayCommand]
    public void CreateCard()
    {
        if (this.SelectedBoard is null || !this.CardCreation.TryCreateCard())
        {
            return;
        }

        this.RefreshBoardCards();
        this.ClosePane();
        this.CardCreation.Reset();
    }

    /// <summary>
    /// Closes the new card form.
    /// </summary>
    [RelayCommand]
    public void CancelCreateCard() => this.ClosePane();

    /// <summary>
    /// Opens the selected board's member pane.
    /// </summary>
    [RelayCommand]
    public void OpenManageMembers()
    {
        if (this.SelectedBoard is null)
        {
            return;
        }

        this.MemberManagement.Reset();
        this.ActivePanel = SidePanel.ManageMembers;
    }

    /// <summary>
    /// Adds the selected account to the board.
    /// </summary>
    [RelayCommand]
    public void AddBoardMember()
    {
        if (this.MemberManagement.TryAddMember())
        {
            this.OnPropertyChanged(nameof(this.AvailableAssignees));
        }
    }

    /// <summary>
    /// Removes the selected member from the board.
    /// </summary>
    [RelayCommand]
    public void RemoveBoardMember()
    {
        if (this.MemberManagement.TryRemoveMember())
        {
            this.OnPropertyChanged(nameof(this.AvailableAssignees));
        }
    }

    /// <summary>
    /// Opens the demo account switcher.
    /// </summary>
    [RelayCommand]
    public void OpenSwapAccount()
    {
        this.AccountSwitcher.Reset();
        this.ActivePanel = SidePanel.SwitchAccount;
    }

    /// <summary>
    /// Opens the active account's card notifications.
    /// </summary>
    [RelayCommand]
    public void OpenNotifications()
    {
        this.NotificationCenter.Refresh();
        this.ActivePanel = SidePanel.Notifications;
    }

    /// <summary>
    /// Opens the selected board's activity history for its owner.
    /// </summary>
    [RelayCommand]
    public void OpenBoardHistory()
    {
        if (!this.CanViewBoardHistory)
        {
            return;
        }

        this.BoardHistory.Refresh();
        this.ActivePanel = SidePanel.BoardHistory;
    }

    /// <summary>
    /// Switches to the chosen account and shows its boards.
    /// </summary>
    [RelayCommand]
    public void SwapAccount()
    {
        if (!this.AccountSwitcher.CanSwitch)
        {
            return;
        }

        var account = this.AccountSwitcher.SelectedAccount!;
        this.SelectedBoard = null;
        this.AppControler.SelectBoard(null);
        this.AppControler.CurrentMember = account;
        this.NotificationCenter.SelectAccount(account);
        this.Boards.Clear();
        foreach (var board in account.Boards)
        {
            this.Boards.Add(board);
        }

        this.MemberManagement.SelectBoard(null);
        this.BoardHistory.SelectBoard(null);
        this.HistoryActionError = string.Empty;
        this.OnPropertyChanged(nameof(this.CurrentAccountName));
        this.OnPropertyChanged(nameof(this.CanManageMembers));
        this.OnPropertyChanged(nameof(this.CanViewBoardHistory));
        this.RefreshWatchState();
        this.ClosePane();
    }

    /// <summary>
    /// Opens a card from the selected board in the details pane.
    /// </summary>
    /// <param name="card">Card chosen from a board column.</param>
    [RelayCommand]
    public void OpenCard(Card card)
    {
        if (this.SelectedBoard?.Cards.Contains(card) != true)
        {
            return;
        }

        this.SelectedCard = card;
        this.ActivePanel = SidePanel.CardDetails;
    }

    /// <summary>
    /// Assigns the selected card to the chosen board member.
    /// </summary>
    [RelayCommand]
    public void AssignSelectedCard()
    {
        if (!this.CanAssignSelectedCard || this.SelectedAssignee is null)
        {
            return;
        }

        try
        {
            this.AppControler.AssignCard(this.SelectedCard!, this.SelectedAssignee);
            this.CardActionError = string.Empty;
            this.SelectedAssignee = this.SelectedCard!.Assignee;
            this.OnPropertyChanged(nameof(this.CurrentAssigneeName));
            this.RefreshBoardCards();
            this.RefreshMoveOptions();
            this.RefreshBugVerificationState();
            this.RefreshWatchState();
        }
        catch (System.InvalidOperationException exception)
        {
            this.CardActionError = exception.Message;
            this.SelectedAssignee = this.SelectedCard!.Assignee;
            this.OnPropertyChanged(nameof(this.CurrentAssigneeName));
            this.RefreshBoardCards();
            this.RefreshMoveOptions();
            this.RefreshBugVerificationState();
            this.RefreshWatchState();
        }
    }

    /// <summary>
    /// Starts watching the selected card.
    /// </summary>
    [RelayCommand]
    public void WatchSelectedCard()
    {
        if (!this.CanWatchSelectedCard)
        {
            return;
        }

        try
        {
            this.AppControler.WatchCard(this.SelectedCard!);
            this.CardActionError = string.Empty;
        }
        catch (System.InvalidOperationException exception)
        {
            this.CardActionError = exception.Message;
        }

        this.RefreshWatchState();
    }

    /// <summary>
    /// Stops watching the selected card.
    /// </summary>
    [RelayCommand]
    public void StopWatchingSelectedCard()
    {
        if (!this.CanStopWatchingSelectedCard)
        {
            return;
        }

        try
        {
            this.AppControler.StopWatchingCard(this.SelectedCard!);
            this.CardActionError = string.Empty;
        }
        catch (System.InvalidOperationException exception)
        {
            this.CardActionError = exception.Message;
        }

        this.RefreshWatchState();
    }

    /// <summary>
    /// Undoes the current account's last action.
    /// </summary>
    [RelayCommand]
    public void Undo()
    {
        try
        {
            this.AppControler.Undo();
            this.RefreshAfterHistoryChange();
            this.HistoryActionError = string.Empty;
        }
        catch (System.InvalidOperationException exception)
        {
            this.HistoryActionError = exception.Message;
        }
    }

    /// <summary>
    /// Redoes the current account's last undone action.
    /// </summary>
    [RelayCommand]
    public void Redo()
    {
        try
        {
            this.AppControler.Redo();
            this.RefreshAfterHistoryChange();
            this.HistoryActionError = string.Empty;
        }
        catch (System.InvalidOperationException exception)
        {
            this.HistoryActionError = exception.Message;
        }
    }

    /// <summary>
    /// Verifies the selected bug through the controller.
    /// </summary>
    [RelayCommand]
    public void VerifySelectedBug()
    {
        if (this.SelectedCard is not BugCard bug || !this.CanVerifySelectedBug)
        {
            return;
        }

        try
        {
            this.AppControler.VerifyBug(bug);
            this.CardActionError = string.Empty;
        }
        catch (System.InvalidOperationException exception)
        {
            this.CardActionError = exception.Message;
        }

        this.RefreshBugVerificationState();
    }

    /// <summary>
    /// Moves the selected card to the chosen status.
    /// </summary>
    [RelayCommand]
    public void MoveSelectedCard()
    {
        if (this.SelectedCard is null || !this.CanSubmitMove)
        {
            return;
        }

        try
        {
            this.AppControler.MoveCard(this.SelectedCard, this.SelectedMoveTarget!);
            this.CardActionError = string.Empty;
            this.CardEditor = new CardEditorViewModel(this.AppControler, this.SelectedCard);
        }
        catch (System.InvalidOperationException exception)
        {
            this.CardActionError = exception.Message;
        }

        this.RefreshBoardCards();
        this.RefreshMoveOptions();
        this.OnPropertyChanged(nameof(this.CanAssignSelectedCard));
        this.OnPropertyChanged(nameof(this.CanSubmitAssignment));
        this.RefreshBugVerificationState();
    }

    /// <summary>
    /// Refresh information to supply the new board information.
    /// </summary>
    /// <param name="value">New board selected.</param>
    partial void OnSelectedBoardChanged(Board? value)
    {
        this.ClosePane();
        this.SelectedCard = null;
        this.HistoryActionError = string.Empty;
        this.AppControler.SelectBoard(value);
        this.CardCreation.Reset();
        this.CardCreation.RefreshAvailableCardTypes();
        this.MemberManagement.SelectBoard(value);
        this.OnPropertyChanged(nameof(this.CanManageMembers));
        this.BoardHistory.SelectBoard(this.CanViewBoardHistory ? value : null);
        this.OnPropertyChanged(nameof(this.CanViewBoardHistory));
        this.OnPropertyChanged(nameof(this.AvailableAssignees));
        this.BoardColumns.Clear();
        if (value is not null)
        {
            foreach (var status in value.SupportedBoardStatuses)
            {
                this.BoardColumns.Add(new BoardColumnViewModel(status));
            }

            this.RefreshBoardCards();
        }

        this.OnPropertyChanged(nameof(this.HasActiveBoard));
    }

    /// <summary>
    /// Notifies the details pane when another card is selected.
    /// </summary>
    /// <param name="value">Newly selected card.</param>
    partial void OnSelectedCardChanged(Card? value)
    {
        this.CardEditor = value is null ? null : new CardEditorViewModel(this.AppControler, value);
        this.SelectedAssignee = value?.Assignee;
        this.CardActionError = string.Empty;
        this.OnPropertyChanged(nameof(this.CurrentAssigneeName));
        this.OnPropertyChanged(nameof(this.CanAssignSelectedCard));
        this.OnPropertyChanged(nameof(this.CanSubmitAssignment));
        this.RefreshMoveOptions();
        this.RefreshBugVerificationState();
        this.RefreshWatchState();
    }

    /// <summary>
    /// Updates move availability when another destination is chosen.
    /// </summary>
    /// <param name="value">New move destination.</param>
    partial void OnSelectedMoveTargetChanged(CardStatus? value)
    {
        this.OnPropertyChanged(nameof(this.CanSubmitMove));
    }

    /// <summary>
    /// Updates assignment availability when another member is chosen.
    /// </summary>
    /// <param name="value">New assignee selection.</param>
    partial void OnSelectedAssigneeChanged(Member? value)
    {
        this.OnPropertyChanged(nameof(this.CanSubmitAssignment));
    }

    /// <summary>
    /// Updates the visibility of an undo or redo error.
    /// </summary>
    /// <param name="value">Current error message.</param>
    partial void OnHistoryActionErrorChanged(string value)
    {
        this.OnPropertyChanged(nameof(this.HasHistoryActionError));
    }

    /// <summary>
    /// Refreshes boards and open panes after an undo or redo.
    /// </summary>
    private void RefreshAfterHistoryChange()
    {
        var accessibleBoards = this.AppControler.CurrentMember?.Boards.ToArray() ?? [];
        if (this.SelectedBoard is not null && !accessibleBoards.Contains(this.SelectedBoard))
        {
            this.SelectedBoard = null;
        }

        foreach (var board in this.Boards.Where(board => !accessibleBoards.Contains(board)).ToArray())
        {
            this.Boards.Remove(board);
        }

        foreach (var board in accessibleBoards.Where(board => !this.Boards.Contains(board)))
        {
            this.Boards.Add(board);
        }

        if (this.SelectedCard is not null)
        {
            if (this.SelectedBoard?.Cards.Contains(this.SelectedCard) != true)
            {
                this.SelectedCard = null;
                this.ClosePane();
            }
            else
            {
                this.OnSelectedCardChanged(this.SelectedCard);
            }
        }

        this.RefreshBoardCards();
        this.MemberManagement.SelectBoard(this.SelectedBoard);
        this.BoardHistory.Refresh();
        this.NotificationCenter.Refresh();
        this.OnPropertyChanged(nameof(this.AvailableAssignees));
        this.OnPropertyChanged(nameof(this.CanManageMembers));
        this.OnPropertyChanged(nameof(this.CanViewBoardHistory));
    }

    /// <summary>
    /// Refreshes the visible cards in each column of the selected board.
    /// </summary>
    private void RefreshBoardCards()
    {
        if (this.SelectedBoard is null)
        {
            return;
        }

        foreach (var column in this.BoardColumns)
        {
            column.Refresh(this.SelectedBoard.Cards);
        }
    }

    /// <summary>
    /// Clears an old destination and updates the available move targets.
    /// </summary>
    private void RefreshMoveOptions()
    {
        this.SelectedMoveTarget = null;
        this.OnPropertyChanged(nameof(this.MoveTargets));
        this.OnPropertyChanged(nameof(this.CanSubmitMove));
    }

    /// <summary>
    /// Updates the selected bug's verification details and action availability.
    /// </summary>
    private void RefreshBugVerificationState()
    {
        this.OnPropertyChanged(nameof(this.IsSelectedBug));
        this.OnPropertyChanged(nameof(this.SelectedBugVerifierName));
        this.OnPropertyChanged(nameof(this.IsVerifierAssignee));
        this.OnPropertyChanged(nameof(this.CanVerifySelectedBug));
    }

    /// <summary>
    /// Updates the selected card's watch state and available actions.
    /// </summary>
    private void RefreshWatchState()
    {
        this.OnPropertyChanged(nameof(this.IsWatchingSelectedCard));
        this.OnPropertyChanged(nameof(this.CanWatchSelectedCard));
        this.OnPropertyChanged(nameof(this.CanStopWatchingSelectedCard));
    }

    /// <summary>
    /// Ripple effect for each property changed.
    /// </summary>
    /// <param name="value">New value of the sidepanel.</param>
    partial void OnActivePanelChanged(SidePanel value)
    {
        if (value != SidePanel.CardDetails)
        {
            this.SelectedCard = null;
        }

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
}