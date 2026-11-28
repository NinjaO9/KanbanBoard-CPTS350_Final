// <copyright file="AcceptanceCriterionDetails.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine.CardEditDetails;

/// <summary>Editable values of one acceptance criterion.</summary>
/// <param name="Text">Criterion text.</param>
/// <param name="IsChecked">Whether the criterion is checked.</param>
public sealed record AcceptanceCriterionDetails(string Text, bool IsChecked);