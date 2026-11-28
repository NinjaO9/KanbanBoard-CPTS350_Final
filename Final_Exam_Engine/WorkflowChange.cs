// <copyright file="WorkflowChange.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine;

/// <summary>
/// Handles changes in the workflow (undo and redo certain actions, like moving cards, assigning, etc.)
/// </summary>
public class WorkflowChange
{
    /// <summary>Cards created as a consequence of the move.</summary>
    private readonly List<(Board Board, Card Card)> _addedCards = [];

    /// <summary>Status and waiting changes caused by the move.</summary>
    private readonly List<(Card Card, CardStatus Before, CardStatus After, bool WasWaiting, bool IsWaiting)> _cardChanges = [];

    /// <summary>Pending moves changed by the operation.</summary>
    private readonly List<(Board Board, Card Card, (CardStatus Target, Member Actor)? Before, (CardStatus Target, Member Actor)? After)> _pendingChanges = [];

    /// <summary>Initializes a new instance of the <see cref="WorkflowChange"/> class from two board captures.</summary>
    /// <param name="before">State before the operation.</param>
    /// <param name="after">State after the operation.</param>
    private WorkflowChange(Change before, Change after)
    {
        foreach (var board in before.Boards)
        {
            foreach (var card in after.Cards[board].Except(before.Cards[board]))
            {
                this._addedCards.Add((board, card));
            }

            foreach (var card in before.Cards[board].Intersect(after.Cards[board]))
            {
                var oldState = before.States[card];
                var newState = after.States[card];
                if (oldState != newState)
                {
                    this._cardChanges.Add((card, oldState.Status, newState.Status, oldState.Waiting, newState.Waiting));
                }
            }

            var pendingCards = before.Pending[board].Keys.Concat(after.Pending[board].Keys).Distinct();
            foreach (var card in pendingCards)
            {
                var oldMove = before.Pending[board].TryGetValue(card, out var oldValue) ? oldValue : ((CardStatus, Member)?)null;
                var newMove = after.Pending[board].TryGetValue(card, out var newValue) ? newValue : ((CardStatus, Member)?)null;
                if (oldMove != newMove)
                {
                    this._pendingChanges.Add((board, card, oldMove, newMove));
                }
            }
        }
    }

    /// <summary>Captures state from the given boards.</summary>
    /// <param name="boards">Boards to capture.</param>
    /// <returns>A workflow capture.</returns>
    public static Change CaptureBoards(IEnumerable<Board> boards) => new(boards);

    /// <summary>Finds the workflow changes between two captures.</summary>
    /// <param name="before">Earlier capture.</param>
    /// <param name="after">Later capture.</param>
    /// <returns>The workflow change.</returns>
    public static WorkflowChange Between(Change before, Change after) => new(before, after);

    /// <summary>
    /// Restores the state before the operation.
    /// </summary>
    public void Undo() => this.Apply(true);

    /// <summary>
    /// Restores the state after the operation.
    /// </summary>
    public void Redo() => this.Apply(false);

    /// <summary>
    /// Checks that the change can be redone.
    /// </summary>
    public void ValidateRedo() => this.Validate(false);

    /// <summary>
    /// Applies the captured state in one direction.
    /// </summary>
    /// <param name="before">True to restore the earlier state.</param>
    private void Apply(bool before)
    {
        this.Validate(before);

        if (before)
        {
            foreach (var (board, card) in this._addedCards)
            {
                board.RemoveCard(card.Id);
            }
        }
        else
        {
            foreach (var (board, card) in this._addedCards)
            {
                board.AddCard(card);
            }
        }

        foreach (var change in this._cardChanges)
        {
            change.Card.Status = before ? change.Before : change.After;
            change.Card.IsWaiting = before ? change.WasWaiting : change.IsWaiting;
        }

        foreach (var change in this._pendingChanges)
        {
            change.Board.SetPendingMove(change.Card, before ? change.Before : change.After);
        }
    }

    /// <summary>
    /// Rejects changes that conflict with later work.
    /// </summary>
    /// <param name="before">True to validate undo.</param>
    private void Validate(bool before)
    {
        foreach (var change in this._cardChanges)
        {
            var expectedStatus = before ? change.After : change.Before;
            var expectedWaiting = before ? change.IsWaiting : change.WasWaiting;
            if (change.Card.Status != expectedStatus || change.Card.IsWaiting != expectedWaiting)
            {
                throw new InvalidOperationException("An issue occured where the action cannot be redone safely.");
            }
        }

        foreach (var (board, card) in this._addedCards)
        {
            if (board.Cards.Contains(card) != before)
            {
                throw new InvalidOperationException("A later action changed a recurring card.");
            }
        }

        foreach (var change in this._pendingChanges)
        {
            var moves = change.Board.CapturePendingMoves();
            var current = moves.TryGetValue(change.Card, out var value) ? value : ((CardStatus, Member)?)null;
            var expected = before ? change.After : change.Before;
            if (current != expected)
            {
                throw new InvalidOperationException("A later action changed a pending move.");
            }
        }
    }

    /// <summary>
    /// A snapshot of the change that occured.
    /// </summary>
    public class Change
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Change"/> class with the current workflow state.
        /// </summary>
        /// <param name="boards">Boards to capture.</param>
        public Change(IEnumerable<Board> boards)
        {
            this.Boards = boards.Distinct().ToArray();
            this.Cards = this.Boards.ToDictionary(board => board, board => board.Cards.ToArray());
            this.States = this.Cards.Values.SelectMany(cards => cards).Distinct().ToDictionary(card => card, card => (card.Status ?? throw new InvalidOperationException("Board card has no status."), card.IsWaiting));
            this.Pending = this.Boards.ToDictionary(board => board, board => board.CapturePendingMoves());
        }

        /// <summary>
        /// Gets captured boards.
        /// </summary>
        public Board[] Boards { get; }

        /// <summary>
        /// Gets the cards on each board.
        /// </summary>
        public Dictionary<Board, Card[]> Cards { get; }

        /// <summary>
        /// Gets each card's status and waiting state.
        /// </summary>
        public Dictionary<Card, (CardStatus Status, bool Waiting)> States { get; }

        /// <summary>
        /// Gets pending moves on each board.
        /// </summary>
        public Dictionary<Board, Dictionary<Card, (CardStatus Target, Member Actor)>> Pending { get; }
    }
}