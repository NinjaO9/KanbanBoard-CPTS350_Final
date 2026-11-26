// <copyright file="MainViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Final_Exam_UI.Models;

namespace Final_Exam_UI.ViewModels;

/// <inheritdoc />
public partial class MainViewModel : ViewModelBase
{
    /// <inheritdoc />
    public MainViewModel()
    {
        this.IsPaneOpen = false;
        this.MenuItems = new ObservableCollection<Button>();
    }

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
    /// Method to handle opening and closing the side panel.
    /// </summary>
    public void TogglePaneCommand() => this.IsPaneOpen = !this.IsPaneOpen;
}