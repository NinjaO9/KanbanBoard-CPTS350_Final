// <copyright file="CreateCardViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Final_Exam_Engine;

namespace Final_Exam_UI.ViewModels;

/// <summary>
/// Holds the basic inputs for creating a card on the selected board.
/// </summary>
public partial class CreateCardViewModel : ViewModelBase
{
    /// <summary>
    /// Controller used to create cards on the selected board.
    /// </summary>
    private readonly ApplicationController _controller;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateCardViewModel"/> class.
    /// </summary>
    /// <param name="controller">Controller used to create cards.</param>
    public CreateCardViewModel(ApplicationController controller)
    {
        this._controller = controller;
    }

    /// <summary>
    /// Gets the card types supported by the selected board.
    /// </summary>
    public IReadOnlyList<string> AvailableCardTypes => this._controller.AvailableCardTypes.ToArray();

    /// <summary>
    /// Gets or sets the selected card type.
    /// </summary>
    [ObservableProperty]
    public partial string? SelectedCardType { get; set; }

    /// <summary>
    /// Gets or sets the card title.
    /// </summary>
    [ObservableProperty]
    public partial string NewCardTitle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the card description.
    /// </summary>
    [ObservableProperty]
    public partial string NewCardDescription { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the validation message.
    /// </summary>
    [ObservableProperty]
    public partial string Error { get; set; } = string.Empty;

    /// <summary>
    /// Clears the new card form.
    /// </summary>
    public void Reset()
    {
        this.SelectedCardType = null;
        this.NewCardTitle = string.Empty;
        this.NewCardDescription = string.Empty;
        this.Error = string.Empty;
    }

    /// <summary>
    /// Notifies the form when another board is selected.
    /// </summary>
    public void RefreshAvailableCardTypes() => this.OnPropertyChanged(nameof(this.AvailableCardTypes));

    /// <summary>
    /// Creates a card when the required inputs are valid.
    /// </summary>
    /// <returns>Whether a card was created.</returns>
    public bool TryCreateCard()
    {
        if (this.SelectedCardType is null || string.IsNullOrWhiteSpace(this.NewCardTitle))
        {
            this.Error = "Choose a card type and enter a title.";
            return false;
        }

        this._controller.CreateCard(this.SelectedCardType, this.NewCardTitle.Trim(), this.NewCardDescription);
        this.Error = string.Empty;
        return true;
    }
}