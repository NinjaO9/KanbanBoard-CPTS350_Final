// <copyright file="CardEditorViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Final_Exam_Engine;
using Final_Exam_Engine.CardEditDetails;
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
        this.DueDateText = card.DueDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;
        this.Severity = (card as BugCard)?.Severity ?? BugSeverity.Medium;
        this.RecurrenceDaysText = card switch
        {
            FunCard fun => fun.RecurrenceDays?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
            ChoreCard chore => chore.RecurrenceDays?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
            _ => string.Empty,
        };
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
    /// Gets a value indicating whether the selected card is a bug.
    /// </summary>
    public bool IsBugCard => this.Card is BugCard;

    /// <summary>
    /// Gets a value indicating whether the selected card supports recurrence.
    /// </summary>
    public bool IsRecurringCard => this.Card is FunCard or ChoreCard;

    /// <summary>
    /// Gets the available bug severity values.
    /// </summary>
    public BugSeverity[] BugSeverities { get; } = Enum.GetValues<BugSeverity>();

    /// <summary>
    /// Gets the due date text for display.
    /// </summary>
    public string DueDateDisplay => this.Card.DueDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "None";

    /// <summary>
    /// Gets the recurrence interval text for display.
    /// </summary>
    public string RecurrenceDaysDisplay => this.Card switch
    {
        FunCard fun => fun.RecurrenceDays?.ToString(CultureInfo.InvariantCulture) ?? "None",
        ChoreCard chore => chore.RecurrenceDays?.ToString(CultureInfo.InvariantCulture) ?? "None",
        _ => "None",
    };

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
    /// Gets or sets the optional due date in YYYY-MM-DD format.
    /// </summary>
    [ObservableProperty]
    public partial string DueDateText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the bug severity.
    /// </summary>
    [ObservableProperty]
    public partial BugSeverity Severity { get; set; }

    /// <summary>
    /// Gets or sets the optional recurrence interval in days.
    /// </summary>
    [ObservableProperty]
    public partial string RecurrenceDaysText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the text of a new acceptance criterion.
    /// </summary>
    [ObservableProperty]
    public partial string NewCriterionText { get; set; } = string.Empty;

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

        DateTime? dueDate = null;
        if (!string.IsNullOrWhiteSpace(this.DueDateText))
        {
            if (!DateTime.TryParseExact(this.DueDateText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
            {
                this.Error = "Due date must use YYYY-MM-DD.";
                return;
            }

            dueDate = parsedDate;
        }

        int? recurrenceDays = null;
        if (this.IsRecurringCard && !string.IsNullOrWhiteSpace(this.RecurrenceDaysText))
        {
            if (!int.TryParse(this.RecurrenceDaysText, NumberStyles.None, CultureInfo.InvariantCulture, out var parsedDays) || parsedDays <= 0)
            {
                this.Error = "Recurrence must be a positive number of days.";
                return;
            }

            recurrenceDays = parsedDays;
        }

        try
        {
            var details = this.Card.CaptureEditDetails() with
            {
                Title = this.Title.Trim(),
                Description = this.Description,
                DueDate = dueDate,
            };
            details = details switch
            {
                BugCardEditDetails bug => bug with { Severity = this.Severity },
                FunCardEditDetails fun => fun with { RecurrenceDays = recurrenceDays },
                ChoreCardEditDetails chore => chore with { RecurrenceDays = recurrenceDays },
                _ => details,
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
    /// Adds a criterion to the selected feature card.
    /// </summary>
    [RelayCommand]
    public void AddCriterion()
    {
        if (!this.IsEditable || this.Card is not FeatureCard feature)
        {
            return;
        }

        var text = this.NewCriterionText.Trim();
        if (text.Length == 0)
        {
            this.Error = "Enter a criterion before adding it.";
            return;
        }

        var current = (FeatureCardEditDetails)feature.CaptureEditDetails();
        var criteria = current.AcceptanceCriteria!.Append(new AcceptanceCriterionDetails(text, false)).ToArray();
        if (this.TryApplyCriteria(current with { AcceptanceCriteria = criteria }))
        {
            this.Criteria.Add(new CriterionRowViewModel(this, feature.Criteria[^1]));
            this.NewCriterionText = string.Empty;
            this.RefreshCriterionAvailability();
        }
    }

    /// <summary>
    /// Renames a criterion while preserving its checked state.
    /// </summary>
    /// <param name="row">Criterion whose text changed.</param>
    internal void RenameCriterion(CriterionRowViewModel row)
    {
        var index = this.Criteria.IndexOf(row);
        if (this.Card is not FeatureCard feature || index < 0)
        {
            return;
        }

        if (!this.IsEditable)
        {
            row.SetTextWithoutCommit(feature.Criteria[index].Text);
            return;
        }

        var text = row.Text.Trim();
        if (text.Length == 0)
        {
            this.Error = "A criterion needs text.";
            row.SetTextWithoutCommit(feature.Criteria[index].Text);
            return;
        }

        var current = (FeatureCardEditDetails)feature.CaptureEditDetails();
        var criteria = current.AcceptanceCriteria!.ToArray();
        criteria[index] = criteria[index] with { Text = text };
        if (this.TryApplyCriteria(current with { AcceptanceCriteria = criteria }))
        {
            row.SetTextWithoutCommit(text);
        }
        else
        {
            row.SetTextWithoutCommit(feature.Criteria[index].Text);
        }
    }

    /// <summary>
    /// Removes a criterion while keeping at least one on the feature.
    /// </summary>
    /// <param name="row">Criterion to remove.</param>
    internal void RemoveCriterion(CriterionRowViewModel row)
    {
        var index = this.Criteria.IndexOf(row);
        if (!this.IsEditable || this.Card is not FeatureCard feature || index < 0)
        {
            return;
        }

        if (this.Criteria.Count <= 1)
        {
            this.Error = "A feature needs at least one criterion.";
            return;
        }

        var current = (FeatureCardEditDetails)feature.CaptureEditDetails();
        var criteria = current.AcceptanceCriteria!.Where((_, position) => position != index).ToArray();
        if (this.TryApplyCriteria(current with { AcceptanceCriteria = criteria }))
        {
            this.Criteria.RemoveAt(index);
            this.RefreshCriterionAvailability();
        }
    }

    /// <summary>
    /// Applies one checkbox change through the controller.
    /// </summary>
    /// <param name="row">Criterion row changed by the user.</param>
    /// <param name="isChecked">Requested checked state.</param>
    internal void CheckCriterion(CriterionRowViewModel row, bool isChecked)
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
        this.DueDateText = this.Card.DueDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;
        this.Severity = (this.Card as BugCard)?.Severity ?? BugSeverity.Medium;
        this.RecurrenceDaysText = this.Card switch
        {
            FunCard fun => fun.RecurrenceDays?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
            ChoreCard chore => chore.RecurrenceDays?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
            _ => string.Empty,
        };
        this.OnPropertyChanged(nameof(this.DueDateDisplay));
        this.OnPropertyChanged(nameof(this.RecurrenceDaysDisplay));
        this.Error = string.Empty;
    }

    /// <summary>
    /// Applies a new feature criteria snapshot through the controller.
    /// </summary>
    /// <param name="details">Feature details with updated criteria.</param>
    /// <returns>Whether the edit succeeded.</returns>
    private bool TryApplyCriteria(FeatureCardEditDetails details)
    {
        try
        {
            this._controller.EditCard(this.Card, details);
            this.Error = string.Empty;
            return true;
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            this.Error = exception.Message;
            return false;
        }
    }

    /// <summary>
    /// Updates Remove button availability after the criterion count changes.
    /// </summary>
    private void RefreshCriterionAvailability()
    {
        foreach (var row in this.Criteria)
        {
            row.RefreshAvailability();
        }
    }
}