// <copyright file="CriterionRowViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Final_Exam_Engine.Cards;

namespace Final_Exam_UI.ViewModels;

/// <summary>
/// Displays one feature criterion and routes check changes through the editor.
/// </summary>
public partial class CriterionRowViewModel : ViewModelBase
{
    /// <summary>
    /// Editor that applies criterion changes.
    /// </summary>
    private readonly CardEditorViewModel _editor;

    /// <summary>
    /// Prevents a reset from applying another criterion change.
    /// </summary>
    private bool _loading;

    /// <summary>
    /// Initializes a new instance of the <see cref="CriterionRowViewModel"/> class.
    /// </summary>
    /// <param name="editor">Parent card editor.</param>
    /// <param name="criterion">Criterion to display.</param>
    public CriterionRowViewModel(CardEditorViewModel editor, AcceptanceCriterion criterion)
    {
        this._editor = editor;
        this._loading = true;
        this.Text = criterion.Text;
        this.IsChecked = criterion.IsChecked;
        this._loading = false;
    }

    /// <summary>
    /// Gets or sets the criterion text.
    /// </summary>
    [ObservableProperty]
    public partial string Text { get; set; }

    /// <summary>
    /// Gets a value indicating whether the criterion may be checked.
    /// </summary>
    public bool CanCheck => this._editor.IsEditable;

    /// <summary>
    /// Gets a value indicating whether this criterion may be removed.
    /// </summary>
    public bool CanRemove => this.CanCheck && this._editor.Criteria.Count > 1;

    /// <summary>
    /// Gets or sets the checkbox state.
    /// </summary>
    [ObservableProperty]
    public partial bool IsChecked { get; set; }

    /// <summary>
    /// Removes this criterion from its feature card.
    /// </summary>
    [RelayCommand]
    public void Remove() => this._editor.RemoveCriterion(this);

    /// <summary>
    /// Restores or normalizes the text without starting another rename.
    /// </summary>
    /// <param name="value">Text to display.</param>
    public void SetTextWithoutCommit(string value)
    {
        this._loading = true;
        this.Text = value;
        this._loading = false;
    }

    /// <summary>
    /// Updates whether the Remove button is available.
    /// </summary>
    public void RefreshAvailability() => this.OnPropertyChanged(nameof(this.CanRemove));

    /// <summary>
    /// Restores the checkbox after a rejected change.
    /// </summary>
    /// <param name="value">Current state stored on the card.</param>
    internal void SetCheckedWithoutCommit(bool value)
    {
        this._loading = true;
        this.IsChecked = value;
        this._loading = false;
    }

    /// <summary>
    /// Sends committed text changes to the card editor.
    /// </summary>
    /// <param name="value">Requested criterion text.</param>
    partial void OnTextChanged(string value)
    {
        if (!this._loading)
        {
            this._editor.RenameCriterion(this);
        }
    }

    /// <summary>
    /// Sends user checkbox changes to the card editor.
    /// </summary>
    /// <param name="value">Requested checked state.</param>
    partial void OnIsCheckedChanged(bool value)
    {
        if (!this._loading)
        {
            this._editor.CheckCriterion(this, value);
        }
    }
}