// <copyright file="CreateCardViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Final_Exam_Engine;
using Final_Exam_Engine.Cards;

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
    /// Gets a value indicating whether the selected type is a feature card.
    /// </summary>
    public bool IsFeatureCard => this.SelectedCardType == nameof(FeatureCard);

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
    /// Gets or sets feature acceptance criteria, one per line.
    /// </summary>
    [ObservableProperty]
    public partial string AcceptanceCriteriaText { get; set; } = string.Empty;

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
        this.AcceptanceCriteriaText = string.Empty;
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

        CardDetails? details = null;
        if (this.IsFeatureCard)
        {
            var criteria = this.AcceptanceCriteriaText.Split(
                '\n',
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (criteria.Length == 0)
            {
                this.Error = "Enter at least one acceptance criterion.";
                return false;
            }

            details = new CardDetails(AcceptanceCriteria: criteria);
        }

        this._controller.CreateCard(this.SelectedCardType, this.NewCardTitle.Trim(), this.NewCardDescription, details);
        this.Error = string.Empty;
        return true;
    }

    /// <summary>
    /// Notifies the form when the selected card type changes.
    /// </summary>
    /// <param name="value">Newly selected card type.</param>
    partial void OnSelectedCardTypeChanged(string? value)
    {
        this.OnPropertyChanged(nameof(this.IsFeatureCard));
    }
}