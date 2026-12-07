// <copyright file="BoardHistoryViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Final_Exam_Engine;

namespace Final_Exam_UI.ViewModels;

/// <summary>
/// Displays the selected board's activity history.
/// </summary>
public class BoardHistoryViewModel : ViewModelBase
{
    /// <summary>
    /// Board whose history is displayed.
    /// </summary>
    private Board? _board;

    /// <summary>
    /// Initializes a new instance of the <see cref="BoardHistoryViewModel"/> class.
    /// </summary>
    public BoardHistoryViewModel()
    {
        this.Items = [];
    }

    /// <summary>
    /// Gets the selected board's activity, newest first.
    /// </summary>
    public ObservableCollection<BoardHistoryItemViewModel> Items { get; }

    /// <summary>
    /// Gets a value indicating whether there is no board activity.
    /// </summary>
    public bool HasNoHistory => this.Items.Count == 0;

    /// <summary>
    /// Changes the board whose history is displayed.
    /// </summary>
    /// <param name="board">Board available to the current owner.</param>
    public void SelectBoard(Board? board)
    {
        if (this._board is not null)
        {
            this._board.PropertyChanged -= this.OnBoardChanged;
        }

        this._board = board;
        if (board is not null)
        {
            board.PropertyChanged += this.OnBoardChanged;
        }

        this.Refresh();
    }

    /// <summary>
    /// Loads the selected board's recorded activity.
    /// </summary>
    public void Refresh()
    {
        this.Items.Clear();
        if (this._board is not null)
        {
            foreach (var entry in this._board.History
                         .Select((item, index) => (Item: item, Index: index))
                         .OrderByDescending(item => item.Item.At)
                         .ThenByDescending(item => item.Index)
                         .Select(item => item.Item))
            {
                this.Items.Add(new BoardHistoryItemViewModel(entry));
            }
        }

        this.OnPropertyChanged(nameof(this.HasNoHistory));
    }

    /// <summary>
    /// Refreshes the pane when the selected board records activity.
    /// </summary>
    /// <param name="sender">Board that changed.</param>
    /// <param name="args">Changed board property.</param>
    private void OnBoardChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(Board.History))
        {
            this.Refresh();
        }
    }
}