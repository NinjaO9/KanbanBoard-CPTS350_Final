// <copyright file="BoardColumnViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Final_Exam_Engine;
using Final_Exam_Engine.Cards;

namespace Final_Exam_UI.ViewModels;

/// <summary>
/// Displays cards in a board's column.
/// </summary>
public class BoardColumnViewModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BoardColumnViewModel"/> class.
    /// </summary>
    /// <param name="status">Status to represent in this column.</param>
    public BoardColumnViewModel(CardStatus status)
    {
        this.Status = status.Status;
    }

    /// <summary>
    /// Gets the displayed status.
    /// </summary>
    public string Status { get; }

    /// <summary>
    /// Gets cards in this column.
    /// </summary>
    public ObservableCollection<Card> Cards { get; } = [];

    /// <summary>
    /// Refreshes cards matching this column.
    /// </summary>
    /// <param name="cards">Cards on the board.</param>
    public void Refresh(IEnumerable<Card> cards)
    {
        var matchingCards = cards.Where(card => card.Status?.Status == this.Status).ToArray();
        this.Cards.Clear();
        foreach (var card in matchingCards)
        {
            this.Cards.Add(card);
        }
    }
}