// <copyright file="CardEditorViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Final_Exam_Engine;
using Final_Exam_Engine.Cards;

namespace Final_Exam_UI.ViewModels;

/// <summary>
/// Holds draft edits for one card and saves them through the controller.
/// </summary>
public partial class CardEditorViewModel : ViewModelBase
{
    /// <summary>
    /// Controller used to apply card edits.
    /// </summary>
    private readonly ApplicationController _controller;

    /// <summary>
    /// Initializes a new instance of the <see cref="CardEditorViewModel"/> class.
    /// </summary>
    /// <param name="controller">Controller for card edits.</param>
    /// <param name="card">Card to display and edit.</param>
    public CardEditorViewModel(ApplicationController controller, Card card)
    {
        this._controller = controller;
        this.Card = card;
        this.Title = card.Title;
        this.Description = card.Description;
        this.Criteria = [];
        if (card is FeatureCard feature)
        {
            foreach (var criterion in feature.Criteria)
            {
                this.Criteria.Add(new CriterionRowViewModel(this, criterion));
            }
        }
    }

    /// <summary>
    /// Gets the card being displayed.
    /// </summary>
    public Card Card { get; }

    /// <summary>
    /// Gets the selected card's type name.
    /// </summary>
    public string CardType => this.Card.GetType().Name;

    /// <summary>
    /// Gets a value indicating whether the card is a feature.
    /// </summary>
    public bool IsFeatureCard => this.Card is FeatureCard;

    /// <summary>
    /// Gets the feature's acceptance criteria for display and checking.
    /// </summary>
    public ObservableCollection<CriterionRowViewModel> Criteria { get; }

    /// <summary>
    /// Gets a value indicating whether the card can be edited.
    /// </summary>
    public bool IsEditable => this.Card.Status?.Status != "Done";

    /// <summary>
    /// Gets a value indicating whether the card content is being viewed.
    /// </summary>
    public bool IsViewing => !this.IsEditing;

    /// <summary>
    /// Gets or sets a value indicating whether the card content is being edited.
    /// </summary>
    [ObservableProperty]
    public partial bool IsEditing { get; set; }

    /// <summary>
    /// Gets or sets the proposed title.
    /// </summary>
    [ObservableProperty]
    public partial string Title { get; set; }

    /// <summary>
    /// Gets or sets the proposed description.
    /// </summary>
    [ObservableProperty]
    public partial string Description { get; set; }

    /// <summary>
    /// Gets or sets the edit validation message.
    /// </summary>
    [ObservableProperty]
    public partial string Error { get; set; } = string.Empty;

    /// <summary>
    /// Starts editing with current values from the card.
    /// </summary>
    [RelayCommand]
    public void BeginEdit()
    {
        if (!this.IsEditable)
        {
            return;
        }

        this.ResetDraft();
        this.IsEditing = true;
    }

    /// <summary>
    /// Applies the draft through the controller's undoable edit operation.
    /// </summary>
    [RelayCommand]
    public void Save()
    {
        if (!this.IsEditing || !this.IsEditable)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(this.Title))
        {
            this.Error = "Enter a card title.";
            return;
        }

        try
        {
            var details = this.Card.CaptureEditDetails() with
            {
                Title = this.Title.Trim(),
                Description = this.Description,
            };
            this._controller.EditCard(this.Card, details);
            this.ResetDraft();
            this.IsEditing = false;
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            this.Error = exception.Message;
        }
    }

    /// <summary>
    /// Discards the draft and returns to the card details view.
    /// </summary>
    [RelayCommand]
    public void Cancel()
    {
        this.ResetDraft();
        this.IsEditing = false;
    }

    /// <summary>
    /// Applies one checkbox change through the controller.
    /// </summary>
    /// <param name="row">Criterion row changed by the user.</param>
    /// <param name="isChecked">Requested checked state.</param>
    public void CheckCriterion(CriterionRowViewModel row, bool isChecked)
    {
        var index = this.Criteria.IndexOf(row);
        if (this.Card is not FeatureCard feature || index < 0)
        {
            return;
        }

        if (!this.IsEditable)
        {
            row.SetCheckedWithoutCommit(feature.Criteria[index].IsChecked);
            return;
        }

        try
        {
            this._controller.CheckCriterion(feature, index, isChecked);
            this.Error = string.Empty;
        }
        catch (InvalidOperationException exception)
        {
            this.Error = exception.Message;
            row.SetCheckedWithoutCommit(feature.Criteria[index].IsChecked);
        }
    }

    /// <summary>
    /// Notifies the view when edit mode changes.
    /// </summary>
    /// <param name="value">Whether editing is active.</param>
    partial void OnIsEditingChanged(bool value)
    {
        this.OnPropertyChanged(nameof(this.IsViewing));
    }

    /// <summary>
    /// Reloads the draft from the card.
    /// </summary>
    private void ResetDraft()
    {
        this.Title = this.Card.Title;
        this.Description = this.Card.Description;
        this.Error = string.Empty;
    }
}