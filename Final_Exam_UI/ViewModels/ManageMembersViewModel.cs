// <copyright file="ManageMembersViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Final_Exam_Engine;

namespace Final_Exam_UI.ViewModels;

/// <summary>
/// Holds the selected board's member management state.
/// </summary>
public partial class ManageMembersViewModel : ViewModelBase
{
    /// <summary>
    /// Controller used for member operations.
    /// </summary>
    private readonly ApplicationController _controller;

    /// <summary>
    /// Board whose members are displayed in the pane.
    /// </summary>
    private Board? _board;

    /// <summary>
    /// Initializes a new instance of the <see cref="ManageMembersViewModel"/> class.
    /// </summary>
    /// <param name="controller">Controller used to manage board members.</param>
    public ManageMembersViewModel(ApplicationController controller)
    {
        this._controller = controller;
    }

    /// <summary>
    /// Gets the people on the selected board, including its owner.
    /// </summary>
    public IReadOnlyList<Member> BoardMembers => this._board is null ? [] : this._board.Members.Prepend(this._board.Owner).ToArray();

    /// <summary>
    /// Gets registered accounts that are not on the selected board.
    /// </summary>
    public IReadOnlyList<Member> AvailableMembersToAdd => this._board is null ? [] : this._controller.Members.Where(member => member != this._board.Owner && !this._board.Members.Contains(member)).ToArray();

    /// <summary>
    /// Gets board members who can be removed by the owner.
    /// </summary>
    public IReadOnlyList<Member> RemovableMembers => this._board is null ? [] : this._board.Members.ToArray();

    /// <summary>
    /// Gets or sets the account selected for addition to the board.
    /// </summary>
    [ObservableProperty]
    public partial Member? SelectedMemberToAdd { get; set; }

    /// <summary>
    /// Gets or sets the board member selected for removal.
    /// </summary>
    [ObservableProperty]
    public partial Member? SelectedMemberToRemove { get; set; }

    /// <summary>
    /// Gets or sets an error from adding a board member.
    /// </summary>
    [ObservableProperty]
    public partial string Error { get; set; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether the selected account can be added.
    /// </summary>
    public bool CanAddMember => this._board?.Owner == this._controller.CurrentMember && this.SelectedMemberToAdd is not null;

    /// <summary>
    /// Gets a value indicating whether the selected member can be removed.
    /// </summary>
    public bool CanRemoveMember => this._board?.Owner == this._controller.CurrentMember && this.SelectedMemberToRemove is not null;

    /// <summary>
    /// Refreshes the member lists for a newly selected board.
    /// </summary>
    /// <param name="board">Board selected in the main view.</param>
    public void SelectBoard(Board? board)
    {
        this._board = board;
        this.Reset();
        this.OnPropertyChanged(nameof(this.BoardMembers));
        this.OnPropertyChanged(nameof(this.AvailableMembersToAdd));
        this.OnPropertyChanged(nameof(this.RemovableMembers));
        this.OnPropertyChanged(nameof(this.CanAddMember));
        this.OnPropertyChanged(nameof(this.CanRemoveMember));
    }

    /// <summary>
    /// Clears the form selection and error.
    /// </summary>
    public void Reset()
    {
        this.SelectedMemberToAdd = null;
        this.SelectedMemberToRemove = null;
        this.Error = string.Empty;
    }

    /// <summary>
    /// Attempts to add the selected account to the board.
    /// </summary>
    /// <returns>Whether the member was added.</returns>
    public bool TryAddMember()
    {
        if (!this.CanAddMember)
        {
            return false;
        }

        try
        {
            this._controller.AddBoardMember(this.SelectedMemberToAdd!);
            this.Reset();
            this.OnPropertyChanged(nameof(this.BoardMembers));
            this.OnPropertyChanged(nameof(this.AvailableMembersToAdd));
            this.OnPropertyChanged(nameof(this.RemovableMembers));
            return true;
        }
        catch (InvalidOperationException exception)
        {
            this.Error = exception.Message;
            return false;
        }
    }

    /// <summary>
    /// Attempts to remove the selected member from the board.
    /// </summary>
    /// <returns>Whether the member was removed.</returns>
    public bool TryRemoveMember()
    {
        if (!this.CanRemoveMember)
        {
            return false;
        }

        try
        {
            this._controller.RemoveBoardMember(this.SelectedMemberToRemove!);
            this.Reset();
            this.OnPropertyChanged(nameof(this.BoardMembers));
            this.OnPropertyChanged(nameof(this.AvailableMembersToAdd));
            this.OnPropertyChanged(nameof(this.RemovableMembers));
            return true;
        }
        catch (InvalidOperationException exception)
        {
            this.Error = exception.Message;
            return false;
        }
    }

    /// <summary>
    /// Updates the add action when another account is chosen.
    /// </summary>
    /// <param name="value">Account selected for addition.</param>
    partial void OnSelectedMemberToAddChanged(Member? value)
    {
        this.OnPropertyChanged(nameof(this.CanAddMember));
    }

    /// <summary>
    /// Updates the remove action when another board member is chosen.
    /// </summary>
    /// <param name="value">Member selected for removal.</param>
    partial void OnSelectedMemberToRemoveChanged(Member? value)
    {
        this.OnPropertyChanged(nameof(this.CanRemoveMember));
    }
}