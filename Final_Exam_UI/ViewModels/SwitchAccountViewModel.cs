// <copyright file="SwitchAccountViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using Final_Exam_Engine;

namespace Final_Exam_UI.ViewModels;

/// <summary>
/// Holds the account choice for the demo account switcher.
/// </summary>
public partial class SwitchAccountViewModel : ViewModelBase
{
    /// <summary>
    /// Controller that holds the registered accounts.
    /// </summary>
    private readonly ApplicationController _controller;

    /// <summary>
    /// Initializes a new instance of the <see cref="SwitchAccountViewModel"/> class.
    /// </summary>
    /// <param name="controller">Controller that holds the registered accounts.</param>
    public SwitchAccountViewModel(ApplicationController controller)
    {
        this._controller = controller;
    }

    /// <summary>
    /// Gets the registered demo accounts.
    /// </summary>
    public IReadOnlyList<Member> Accounts => this._controller.Members;

    /// <summary>
    /// Gets or sets the account chosen in the switcher.
    /// </summary>
    [ObservableProperty]
    public partial Member? SelectedAccount { get; set; }

    /// <summary>
    /// Gets a value indicating whether another account has been chosen.
    /// </summary>
    public bool CanSwitch => this.SelectedAccount is not null && this.SelectedAccount != this._controller.CurrentMember;

    /// <summary>
    /// Selects the current account when the pane opens.
    /// </summary>
    public void Reset()
    {
        this.SelectedAccount = this._controller.CurrentMember;
        this.OnPropertyChanged(nameof(this.CanSwitch));
    }

    /// <summary>
    /// Updates the switch action when the account choice changes.
    /// </summary>
    /// <param name="value">Newly selected account.</param>
    partial void OnSelectedAccountChanged(Member? value)
    {
        this.OnPropertyChanged(nameof(this.CanSwitch));
    }
}