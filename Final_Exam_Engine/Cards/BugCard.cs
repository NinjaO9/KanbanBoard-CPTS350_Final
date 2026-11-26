// <copyright file="BugCard.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine.Cards;

/// <summary>
/// Card to signal a bug.
/// </summary>
public class BugCard : Card
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BugCard"/> class.
    /// </summary>
    /// <param name="creator">Creator of this card.</param>
    /// <param name="title">Title of this card.</param>
    /// <param name="description">Description of this card.</param>
    public BugCard(Member creator, string title, string description = "")
        : base(creator, title, description)
    {
    }
        
}