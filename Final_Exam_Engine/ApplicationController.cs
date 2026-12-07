// <copyright file="ApplicationController.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.Actions;
using Final_Exam_Engine.Cards;
using CardEditData = Final_Exam_Engine.CardEditDetails.CardEditDetails;

namespace Final_Exam_Engine;

/// <summary>
/// Interface for the GUI to interact with the engine.
/// </summary>
public class ApplicationController
{
    /// <summary>Undo histories for each member.</summary>
    private readonly Dictionary<Member, UndoRedoManager> _histories = [];

    /// <summary>The signed-in member.</summary>
    private Member? _currentMember;

    /// <summary>The selected board.</summary>
    private Board? _currentBoard;

    /// <summary>Creates board templates.</summary>
    private BoardFactory _boardFactory = new BoardFactory();

    /// <summary>Creates card types.</summary>
    private CardFactory _cardFactory = new CardFactory();

    /// <summary>Initializes a new instance of the <see cref="ApplicationController"/> class.</summary>
    public ApplicationController()
    {
        this._currentMember = null;
        this._currentBoard = null;
    }

    /// <summary>Gets or sets the signed-in member.</summary>
    public Member? CurrentMember
    {
        get => this._currentMember;
        set => this._currentMember = value;
    }

    /// <summary>Gets or sets registered members.</summary>
    public List<Member> Members { get; set; } = [];

    /// <summary>Gets card types allowed by the selected board.</summary>
    public IEnumerable<string> AvailableCardTypes
    {
        get => this._currentBoard?.SupportedCardTypes.Select(type => type.Name) ?? Enumerable.Empty<string>();
    }

    /// <summary>Gets available board templates.</summary>
    public IEnumerable<string> BoardTemplates
    {
        get => this._boardFactory.GetAvailableBoardTypes();
    }

    /// <summary>Placeholder for member sign-in.</summary>
    public void Login()
    {
        throw new NotImplementedException();
    }

    /// <summary>Placeholder for member sign-out.</summary>
    public void Logout()
    {
        throw new NotImplementedException();
    }

    /// <summary>Placeholder for member registration.</summary>
    public void Register()
    {
        throw new NotImplementedException();
    }

    /// <summary>Creates a card on the selected board.</summary>
    /// <param name="typeName">Card type to create.</param>
    /// <param name="title">Card title.</param>
    /// <param name="description">Card description.</param>
    /// <param name="details">Optional type-specific details.</param>
    /// <returns>The created card.</returns>
    public Card CreateCard(string typeName, string title, string description, CardDetails? details = null)
    {
        if (this._currentBoard == null)
        {
            throw new InvalidOperationException("There must be an active board to create a card.");
        }

        if (this._currentMember == null)
        {
            throw new InvalidOperationException("There must be an active member to create a card.");
        }

        var card = this._cardFactory.CreateCard(typeName, this._currentMember, title, description);
        if (details is not null)
        {
            if (details.Severity is not null && card is BugCard bug)
            {
                bug.Severity = details.Severity.Value;
            }

            if (details.AcceptanceCriteria is not null && card is FeatureCard feature)
            {
                foreach (var criterion in details.AcceptanceCriteria)
                {
                    feature.AddCriterion(criterion);
                }
            }

            if (details.RecurrenceDays is not null)
            {
                switch (card)
                {
                    case FunCard fun:
                        fun.RecurrenceDays = details.RecurrenceDays;
                        break;
                    case ChoreCard chore:
                        chore.RecurrenceDays = details.RecurrenceDays;
                        break;
                }
            }

            card.DueDate = details.DueDate;
        }

        this.ExecuteAndRecord(new CreateCardAction(this._currentBoard, card, this._currentMember));
        return card;
    }

    /// <summary>Assigns a card to a board member.</summary>
    /// <param name="card">Card to assign.</param>
    /// <param name="assignee">New assignee.</param>
    public void AssignCard(Card card, Member assignee)
    {
        if (this._currentBoard is null || this._currentMember is null)
        {
            throw new InvalidOperationException("Select a board and sign in first.");
        }

        if (card.Assignee != assignee)
        {
            this.ExecuteAndRecord(new AssignCardAction(this._currentBoard, card, assignee, this._currentMember, this.GetAffectedBoards()));
        }
    }

    /// <summary>Moves a card to a permitted status.</summary>
    /// <param name="card">Card to move.</param>
    /// <param name="target">Target status.</param>
    public void MoveCard(Card card, CardStatus target)
    {
        if (this._currentBoard is null || this._currentMember is null)
        {
            throw new InvalidOperationException("Select a board and sign in first.");
        }

        this.ExecuteAndRecord(new MoveCardAction(this._currentBoard, card, target, this._currentMember, this.GetAffectedBoards()));
    }

    /// <summary>Updates a feature's acceptance criterion.</summary>
    /// <param name="card">Feature card to update.</param>
    /// <param name="index">Criterion index.</param>
    /// <param name="isChecked">Whether the criterion is complete.</param>
    public void CheckCriterion(FeatureCard card, int index, bool isChecked)
    {
        if (this._currentBoard is null || this._currentMember is null)
        {
            throw new InvalidOperationException("Select a board and sign in first.");
        }

        if (card.Criteria[index].IsChecked != isChecked)
        {
            this.ExecuteAndRecord(new CheckCriterionAction(this._currentBoard, card, index, isChecked, this._currentMember));
        }
    }

    /// <summary>Verifies a bug for completion.</summary>
    /// <param name="card">Bug card to verify.</param>
    public void VerifyBug(BugCard card)
    {
        if (this._currentBoard is null || this._currentMember is null)
        {
            throw new InvalidOperationException("Select a board and sign in first.");
        }

        if (card.Verifier != this._currentMember)
        {
            this.ExecuteAndRecord(new VerifyBugAction(this._currentBoard, card, this._currentMember));
        }
    }

    /// <summary>Subscribes the current member to card changes.</summary>
    /// <param name="card">Card to watch.</param>
    public void WatchCard(Card card)
    {
        if (this._currentBoard is null || this._currentMember is null || !this._currentBoard.Cards.Contains(card))
        {
            throw new InvalidOperationException("Select a board and sign in first.");
        }

        if (this._currentMember.IsSubscribedTo(card))
        {
            throw new InvalidOperationException("You are already subscribed to this card.");
        }

        this.ExecuteAndRecord(new WatchCardAction(this._currentBoard, card, this._currentMember, watch: true));
    }

    /// <summary>Unsubscribes the current member from card changes.</summary>
    /// <param name="card">Card to stop watching.</param>
    public void StopWatchingCard(Card card)
    {
        if (this._currentBoard is null || this._currentMember is null || !this._currentBoard.Cards.Contains(card))
        {
            throw new InvalidOperationException("Select a board and sign in first.");
        }

        if (!this._currentMember.IsSubscribedTo(card))
        {
            throw new InvalidOperationException("You are not subscribed to this card.");
        }

        this.ExecuteAndRecord(new WatchCardAction(this._currentBoard, card, this._currentMember, watch: false));
    }

    /// <summary>Edits the selected board's card content.</summary>
    /// <param name="card">Card to edit.</param>
    /// <param name="details">Replacement editable values.</param>
    public void EditCard(Card card, CardEditData details)
    {
        ArgumentNullException.ThrowIfNull(details);
        if (this._currentBoard is null || this._currentMember is null ||
            !this._currentBoard.Cards.Contains(card) ||
            (this._currentMember != this._currentBoard.Owner && !this._currentBoard.Members.Contains(this._currentMember)))
        {
            throw new InvalidOperationException("Select an accessible board containing the card first.");
        }

        if (card.Status?.Status == "Done")
        {
            throw new InvalidOperationException("Completed cards cannot be edited.");
        }

        var action = new EditCardAction(this._currentBoard, card, details, this._currentMember);
        if (action.HasChanges)
        {
            this.ExecuteAndRecord(action);
        }
    }

    /// <summary>Placeholder for card deletion.</summary>
    public void DeleteCard()
    {
        throw new NotImplementedException();
    }

    /// <summary>Creates a board for the signed-in member.</summary>
    /// <param name="templateType">Template name.</param>
    /// <param name="boardName">Board name.</param>
    /// <returns>The created board.</returns>
    public Board CreateBoard(string templateType, string boardName)
    {
        if (this._currentMember == null)
        {
            throw new InvalidOperationException("Member must be signed in to create a board.");
        }

        if (string.IsNullOrWhiteSpace(boardName))
        {
            throw new ArgumentException("Board name is required.", nameof(boardName));
        }

        var newBoard = this._boardFactory.CreateBoard(templateType, this._currentMember, boardName);
        this.ExecuteAndRecord(new CreateBoardAction(newBoard, this._currentMember));
        return newBoard;
    }

    /// <summary>Adds a member to the selected board.</summary>
    /// <param name="member">Member to add.</param>
    public void AddBoardMember(Member member)
    {
        if (this._currentBoard is null || this._currentMember is null || this._currentBoard.Owner != this._currentMember)
        {
            throw new InvalidOperationException("Only the selected board's owner can manage members.");
        }

        if (this._currentBoard.Members.Contains(member))
        {
            return;
        }

        this.ExecuteAndRecord(new AddBoardMemberAction(this._currentBoard, member, this._currentMember));
    }

    /// <summary>Removes a member from the selected board.</summary>
    /// <param name="member">Member to remove.</param>
    public void RemoveBoardMember(Member member)
    {
        if (this._currentBoard is null || this._currentMember is null || this._currentBoard.Owner != this._currentMember)
        {
            throw new InvalidOperationException("Only the selected board's owner can manage members.");
        }

        this.ExecuteAndRecord(new RemoveBoardMemberAction(this._currentBoard, member, this._currentMember));
    }

    /// <summary>Selects a board the current member can access.</summary>
    /// <param name="board">Board to select, or null to clear the selection.</param>
    public void SelectBoard(Board? board)
    {
        if (board is not null && this._currentMember?.Boards.Contains(board) != true)
        {
            throw new InvalidOperationException("Member does not have access to this board.");
        }

        this._currentBoard = board;
    }

    /// <summary>Gets the current member's unfinished assigned cards.</summary>
    /// <returns>Cards assigned to the current member.</returns>
    public IEnumerable<Card> GetMyTasks()
    {
        if (this._currentMember == null)
        {
            throw new InvalidOperationException("Member must be signed in to view tasks.");
        }

        return this._currentMember.Boards
            .SelectMany(board => board.Cards)
            .Where(card => card.Assignee == this._currentMember && card.Status?.Status != "Done")
            .DistinctBy(card => card.Id)
            .ToArray();
    }

    /// <summary>Searches accessible cards by title or description.</summary>
    /// <param name="keyword">Text to find.</param>
    /// <returns>Matching cards.</returns>
    public IEnumerable<Card> SearchCards(string keyword)
    {
        if (this._currentMember == null)
        {
            throw new InvalidOperationException("Member must be signed in to search cards.");
        }

        if (string.IsNullOrWhiteSpace(keyword))
        {
            return Array.Empty<Card>();
        }

        return this._currentMember.Boards
            .SelectMany(board => board.Cards)
            .Where(card => card.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || card.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .DistinctBy(card => card.Id)
            .ToArray();
    }

    /// <summary>Placeholder for board management.</summary>
    public void ManageBoard()
    {
        throw new NotImplementedException();
    }

    /// <summary>Placeholder for member management.</summary>
    public void ManageMembers()
    {
        throw new NotImplementedException();
    }

    /// <summary>Undoes the current member's last action.</summary>
    public void Undo()
    {
        if (this._currentMember is null)
        {
            throw new InvalidOperationException("Sign in before undoing an action.");
        }

        this.GetHistory(this._currentMember).Undo();
        if (this._currentBoard is not null && !this._currentMember.Boards.Contains(this._currentBoard))
        {
            this._currentBoard = null;
        }
    }

    /// <summary>Redoes the current member's last undone action.</summary>
    public void Redo()
    {
        if (this._currentMember is null)
        {
            throw new InvalidOperationException("Sign in before redoing an action.");
        }

        this.GetHistory(this._currentMember).Redo();
    }

    /// <summary>Checks whether a board is selected.</summary>
    /// <returns>True when a card can be created.</returns>
    public bool CanCreateCard() => this._currentBoard != null;

    /// <summary>Checks whether a member is signed in.</summary>
    /// <returns>True when a board can be created.</returns>
    public bool CanCreateBoard() => this._currentMember != null;

    /// <summary>Gets or creates a member's undo history.</summary>
    /// <param name="member">History owner.</param>
    /// <returns>The member's undo history.</returns>
    private UndoRedoManager GetHistory(Member member)
    {
        if (!this._histories.TryGetValue(member, out var history))
        {
            history = new UndoRedoManager();
            this._histories.Add(member, history);
        }

        return history;
    }

    /// <summary>Collects boards affected by card workflow changes.</summary>
    /// <returns>Boards to capture for undo.</returns>
    private IReadOnlyList<Board> GetAffectedBoards()
    {
        var boards = this._currentMember?.Boards.Append(this._currentBoard).OfType<Board>().ToList() ?? [];
        foreach (var member in boards.SelectMany(board => board.Members.Append(board.Owner))
                     .Concat(boards.SelectMany(board => board.Cards).Select(card => card.Assignee).OfType<Member>()).Distinct().ToArray())
        {
            boards.AddRange(member.Boards);
        }

        return boards.Distinct().ToArray();
    }

    /// <summary>Executes an action and records it for undo.</summary>
    /// <param name="action">Action to execute.</param>
    private void ExecuteAndRecord(IUndoableAction action)
    {
        action.Execute();
        this.GetHistory(this._currentMember!).AddAction(action);
    }
}