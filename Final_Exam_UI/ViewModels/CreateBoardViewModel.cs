// <copyright file="CreateBoardViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Final_Exam_Engine;

namespace Final_Exam_UI.ViewModels;

public partial class CreateBoardViewModel : ViewModelBase
{
    /// <summary>
    /// Controller to handle board creations.
    /// </summary>
    private readonly ApplicationController _controller;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateBoardViewModel"/> class.
    /// </summary>
    /// <param name="controller">Bridge to Engine.</param>
    public CreateBoardViewModel(ApplicationController controller)
    {
        this._controller = controller;
        this.AvailableTemplates = controller.BoardTemplates.ToArray();
    }

    /// <summary>
    /// Gets available board templates.
    /// </summary>
    public IReadOnlyList<string> AvailableTemplates { get; }

    /// <summary>
    /// Gets or sets the selected template.
    /// </summary>
    [ObservableProperty]
    public partial string? SelectedTemplate { get; set; }

    /// <summary>
    /// Gets or sets the board name input by the user.
    /// </summary>
    [ObservableProperty]
    public partial string NewBoardName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the error created (if exists).
    /// </summary>
    [ObservableProperty]
    public partial string Error { get; set; } = string.Empty;

    /// <summary>
    /// Resets the view model state.
    /// </summary>
    public void Reset()
    {
        this.SelectedTemplate = null;
        this.NewBoardName = string.Empty;
        this.Error = string.Empty;
    }

    /// <summary>
    /// Attempts to create a new board with the given inputs.
    /// </summary>
    /// <returns>The resulting board.</returns>
    public Board? TryCreateBoard()
    {
        if (this.SelectedTemplate is null || string.IsNullOrWhiteSpace(this.NewBoardName))
        {
            this.Error = "Choose a template and enter a board name.";
            return null;
        }

        this.Error = string.Empty;
        return this._controller.CreateBoard(this.SelectedTemplate, this.NewBoardName);
    }
}