// <copyright file="ChoreCard.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.CardEditDetails;
using CardEditData = Final_Exam_Engine.CardEditDetails.CardEditDetails;

namespace Final_Exam_Engine.Cards;

/// <summary>
/// Card for chores.
/// </summary>
public class ChoreCard : Card
{
    /// <summary>
    /// Days for this card to recur.
    /// </summary>
    private int? _recurrenceDays;

    /// <summary>
    /// Initializes a new instance of the <see cref="ChoreCard"/> class.
    /// </summary>
    /// <param name="creator">Creator of this card.</param>
    /// <param name="title">Title of this card.</param>
    /// <param name="description">Description of this card.</param>
    public ChoreCard(Member creator, string title, string description = "")
        : base(creator, title, description)
    {
    }

    /// <inheritdoc/>
    public override bool CountsForCapacity => false;

    /// <summary>
    /// Gets or sets days of recurrence for this card.
    /// </summary>
    public int? RecurrenceDays
    {
        get => this._recurrenceDays;
        set => this.SetField(ref this._recurrenceDays, value);
    }

    /// <inheritdoc />
    public override CardEditData CaptureEditDetails() => new ChoreCardEditDetails(this.Title, this.Description, this.DueDate, this.RecurrenceDays);

    /// <inheritdoc />
    protected override void ValidateEditDetails(CardEditData details)
    {
        if (details is not ChoreCardEditDetails chore)
        {
            throw new ArgumentException("Edit values do not match the chore card.", nameof(details));
        }

        if (chore.RecurrenceDays is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(details), "Recurrence must be a positive number of days.");
        }
    }

    /// <inheritdoc />
    protected override void ApplyTypeEditDetails(CardEditData details) => this.RecurrenceDays = ((ChoreCardEditDetails)details).RecurrenceDays;
}