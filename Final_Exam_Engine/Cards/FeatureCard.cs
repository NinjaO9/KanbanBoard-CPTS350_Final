// <copyright file="FeatureCard.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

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

    /// <inheritdoc/>
    public override bool CanComplete()
    {
        return this._criteria.Count > 0 && this._criteria.All(criterion => criterion.IsChecked);
    }
}