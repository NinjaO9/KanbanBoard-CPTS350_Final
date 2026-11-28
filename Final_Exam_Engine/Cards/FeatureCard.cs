// <copyright file="FeatureCard.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.CardEditDetails;
using CardEditData = Final_Exam_Engine.CardEditDetails.CardEditDetails;

namespace Final_Exam_Engine.Cards;

/// <summary>
/// Card for a feature.
/// </summary>
public class FeatureCard : Card
{
    /// <summary>
    /// Criteria required by the feature to be able to be completed.
    /// </summary>
    private readonly List<AcceptanceCriterion> _criteria = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="FeatureCard"/> class.
    /// </summary>
    /// <param name="creator">Creator of this card.</param>
    /// <param name="title">Title of this card.</param>
    /// <param name="description">Description of this card.</param>
    public FeatureCard(Member creator, string title, string description = "")
        : base(creator, title, description)
    {
    }

    /// <summary>
    /// Gets a value indicating whether check if the criteria required for this card is complete.
    /// (Dev note: I will keep criteria a public setter. There isn't really something requiring special criteria stuff, so I will let it be a simple toggle).
    /// </summary>
    public IReadOnlyList<AcceptanceCriterion> Criteria => this._criteria;

    /// <summary>
    /// Add a criterion to the list.
    /// </summary>
    /// <param name="text">Text label of the criterion.</param>
    /// <exception cref="InvalidOperationException">Invalid text or a completed card.</exception>
    public void AddCriterion(string text)
    {
        if (string.IsNullOrWhiteSpace(text) || this.Status?.Status == "Done")
        {
            throw new InvalidOperationException("A criterion must have text and the card must be editable.");
        }

        this._criteria.Add(new AcceptanceCriterion(text.Trim()));
        this.OnPropertyChanged(nameof(this.Criteria));
    }

    /// <summary>
    /// Sets a criterion to either checked or unchecked.
    /// </summary>
    /// <param name="index">Index of criterion to check.</param>
    /// <param name="isChecked">Value to set criterion.</param>
    /// <exception cref="InvalidOperationException">Card is completed.</exception>
    public void SetCriterionChecked(int index, bool isChecked)
    {
        if (this.Status?.Status == "Done")
        {
            throw new InvalidOperationException("Cannot edit a completed card.");
        }

        this._criteria[index].IsChecked = isChecked;
        this.OnPropertyChanged(nameof(this.Criteria));
    }

    /// <summary>Replaces the feature's criteria.</summary>
    /// <param name="criteria">New criterion values.</param>
    public void ReplaceCriteria(IReadOnlyList<AcceptanceCriterionDetails> criteria)
    {
        if (this.Status?.Status == "Done")
        {
            throw new InvalidOperationException("Cannot edit a completed card.");
        }

        if (criteria.Count == 0 || criteria.Any(criterion => string.IsNullOrWhiteSpace(criterion.Text)))
        {
            throw new ArgumentException("A feature needs criteria with text.", nameof(criteria));
        }

        this._criteria.Clear();
        foreach (var criterion in criteria)
        {
            this._criteria.Add(new AcceptanceCriterion(criterion.Text) { IsChecked = criterion.IsChecked });
        }

        this.OnPropertyChanged(nameof(this.Criteria));
    }

    /// <inheritdoc/>
    public override bool CanComplete()
    {
        return this._criteria.Count > 0 && this._criteria.All(criterion => criterion.IsChecked);
    }

    /// <inheritdoc />
    public override CardEditData CaptureEditDetails() => new FeatureCardEditDetails(
        this.Title,
        this.Description,
        this.DueDate,
        this.Criteria.Select(criterion => new AcceptanceCriterionDetails(criterion.Text, criterion.IsChecked)).ToArray());

    /// <inheritdoc />
    protected override void ValidateEditDetails(CardEditData details)
    {
        if (details is not FeatureCardEditDetails feature ||
            feature.AcceptanceCriteria is not { Count: > 0 } ||
            feature.AcceptanceCriteria.Any(criterion => criterion is null || string.IsNullOrWhiteSpace(criterion.Text)))
        {
            throw new ArgumentException("A feature needs criteria with text.", nameof(details));
        }
    }

    /// <inheritdoc />
    protected override void ApplyTypeEditDetails(CardEditData details)
    {
        var criteria = ((FeatureCardEditDetails)details).AcceptanceCriteria!;
        if (!this.Criteria.Select(criterion => new AcceptanceCriterionDetails(criterion.Text, criterion.IsChecked)).SequenceEqual(criteria))
        {
            this.ReplaceCriteria(criteria);
        }
    }
}