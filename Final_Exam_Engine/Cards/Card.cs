// <copyright file="Card.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine.Cards;

/// <summary>
/// Base card class for other cards to inherit from.
/// </summary>
public abstract class Card
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Card"/> class.
    /// </summary>
    /// <param name="creator">The creator of this card.</param>
    /// <param name="title">The title of this card.</param>
    /// <param name="description">The description of this card.</param>
    protected Card(Member creator, string title, string description = "")
    {
        this.Id = Guid.NewGuid();
        this.Title = title;
        this.Description = description;
        this.Creator = creator;
    }

    /// <summary>
    /// Gets iD for this card.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the title of this card.
    /// </summary>
    public string Title { get; private set; }

    /// <summary>
    /// Gets the description of this card.
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// Gets the creator of this card.
    /// </summary>
    public Member Creator { get; private set; }

    /// <summary>
    /// Gets the dependencies that this card relies on.
    /// </summary>
    public List<Card> Dependencies { get; private set; } = [];

    /// <summary>
    /// Gets the assignee of this card.
    /// </summary>
    public Member? Assignee { get; private set; }

    /// <summary>
    /// Gets the due date of this card.
    /// </summary>
    public DateTime? DueDate { get; private set; }

    /// <summary>
    /// Gets the current status of this card.
    /// </summary>
    public CardStatus? Status { get; private set; }
}