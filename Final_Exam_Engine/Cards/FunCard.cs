// <copyright file="FunCard.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.CardEditDetails;
using CardEditData = Final_Exam_Engine.CardEditDetails.CardEditDetails;

namespace Final_Exam_Engine.Cards;

/// <summary>
/// Card for fun activities.
/// </summary>
public class FunCard : Card
{
    /// <summary>
    /// Days for this card to recur.
    /// </summary>
    private int? _recurrenceDays;

    /// <summary>
    /// Initializes a new instance of the <see cref="FunCard"/> class.
    /// </summary>
    /// <param name="creator">Creator of this card.</param>
    /// <param name="title">Title of this card.</param>
    /// <param name="description">Description of this card.</param>
    public FunCard(Member creator, string title, string description = "")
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
    public override CardEditData CaptureEditDetails() => new FunCardEditDetails(this.Title, this.Description, this.DueDate, this.RecurrenceDays);

    /// <inheritdoc />
    protected override void ValidateEditDetails(CardEditData details)
    {
        if (details is not FunCardEditDetails fun)
        {
            throw new ArgumentException("Edit values do not match the fun card.", nameof(details));
        }

        if (fun.RecurrenceDays is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(details), "Recurrence must be a positive number of days.");
        }
    }

    /// <inheritdoc />
    protected override void ApplyTypeEditDetails(CardEditData details) => this.RecurrenceDays = ((FunCardEditDetails)details).RecurrenceDays;
}