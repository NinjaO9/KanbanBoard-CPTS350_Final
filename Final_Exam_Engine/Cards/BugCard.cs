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
    /// Severity of this bug.
    /// </summary>
    private BugSeverity _severity = BugSeverity.Medium;

    /// <summary>
    /// Member that verified the bug has been fixed.
    /// </summary>
    private Member? _verifier;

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

    /// <summary>
    /// Gets or sets property for the verifier.
    /// </summary>
    public Member? Verifier
    {
        get => this._verifier;
        set => this.SetField(ref this._verifier, value);
    }

    /// <summary>
    /// Gets or sets property to get severity of the bug.
    /// </summary>
    public BugSeverity Severity
    {
        get => this._severity;
        set => this.SetField(ref this._severity, value);
    }

    /// <inheritdoc/>
    public override bool CanComplete()
    {
        return this.Verifier != null && this.Verifier != this.Assignee;
    }

    /// <summary>
    /// Verifies that the bug has been fixed.
    /// </summary>
    /// <param name="member">Member that is verifying the fix.</param>
    public void Verify(Member member)
    {
        if (member == this.Assignee)
        {
            throw new InvalidOperationException("The assignee cannot verify their own bug.");
        }

        this.Verifier = member;
    }
}