// <copyright file="FeatureCardEditDetails.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine.CardEditDetails;

/// <summary>Editable content of a feature.</summary>
/// <param name="Title">Card title.</param>
/// <param name="Description">Card description.</param>
/// <param name="DueDate">Optional due date.</param>
/// <param name="AcceptanceCriteria">Feature criteria.</param>
public sealed record FeatureCardEditDetails(
    string Title,
    string Description,
    DateTime? DueDate,
    IReadOnlyList<AcceptanceCriterionDetails>? AcceptanceCriteria)
    : CardEditDetails(Title, Description, DueDate)
{
    /// <inheritdoc />
    public override CardEditDetails Snapshot() => this with { AcceptanceCriteria = this.AcceptanceCriteria?.ToArray() };

    /// <inheritdoc />
    public override bool ContentEquals(CardEditDetails other) =>
        other is FeatureCardEditDetails feature &&
        this.Title == feature.Title &&
        this.Description == feature.Description &&
        this.DueDate == feature.DueDate &&
        (this.AcceptanceCriteria is null
            ? feature.AcceptanceCriteria is null
            : feature.AcceptanceCriteria is not null && this.AcceptanceCriteria.SequenceEqual(feature.AcceptanceCriteria));
}