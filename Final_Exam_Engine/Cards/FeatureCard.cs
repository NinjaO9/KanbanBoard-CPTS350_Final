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
    /// Gets or sets a value indicating whether check if the criteria required for this card is complete.
    /// (Dev note: I will keep criteria a public setter. There isn't really something requiring special criteria stuff, so I will let it be a simple toggle).
    /// </summary>
    public bool CriteriaComplete
    {
        get;
        set;
    }

    /// <inheritdoc/>
    public override bool CanComplete()
    {
        return this.CriteriaComplete;
    }
}