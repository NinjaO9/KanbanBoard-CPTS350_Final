// <copyright file="CardEditDetails.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine.CardEditDetails;

/// <summary>Editable content shared by every card type.</summary>
/// <param name="Title">Card title.</param>
/// <param name="Description">Card description.</param>
/// <param name="DueDate">Optional due date.</param>
public abstract record CardEditDetails(string Title, string Description, DateTime? DueDate)
{
    /// <summary>Captures a card's editable content.</summary>
    /// <param name="card">Card to capture.</param>
    /// <returns>An independent edit value.</returns>
    public static CardEditDetails FromCard(Card card) => card.CaptureEditDetails();

    /// <summary>Copies mutable values before an action stores them.</summary>
    /// <returns>An independent edit value.</returns>
    public virtual CardEditDetails Snapshot() => this with { };

    /// <summary>Compares editable values.</summary>
    /// <param name="other">Values to compare.</param>
    /// <returns>Whether all editable values match.</returns>
    public virtual bool ContentEquals(CardEditDetails other) => this.Equals(other);
}