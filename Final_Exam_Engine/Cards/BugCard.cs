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
    /// Gets property for the verifier.
    /// </summary>
    public Member? Verifier
    {
        get => this._verifier;
        private set => this.SetField(ref this._verifier, value);
    }

    /// <inheritdoc/>
    public override bool CanComplete()
    {
        return this.Verifier != null;
    }

    /// <summary>
    /// Verifies that the bug has been fixed.
    /// </summary>
    /// <param name="member">Member that is verifying the fix.</param>
    public void Verify(Member member)
    {
        this.Verifier = member;
        this.OnPropertyChanged(nameof(this.Verifier));
    }
}