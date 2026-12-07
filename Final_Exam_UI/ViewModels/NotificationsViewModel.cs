// <copyright file="NotificationsViewModel.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Collections.ObjectModel;
using System.Linq;
using Final_Exam_Engine;
using Final_Exam_Engine.Cards;

namespace Final_Exam_UI.ViewModels;

/// <summary>
/// Displays notifications for the active account's watched cards.
/// </summary>
public class NotificationsViewModel : ViewModelBase
{
    /// <summary>
    /// Account whose notifications are displayed.
    /// </summary>
    private Member? _account;

    /// <summary>
    /// Initializes a new instance of the <see cref="NotificationsViewModel"/> class.
    /// </summary>
    /// <param name="account">Initially active account.</param>
    public NotificationsViewModel(Member? account)
    {
        this.Items = [];
        this.SelectAccount(account);
    }

    /// <summary>
    /// Gets the active account's notifications, newest first.
    /// </summary>
    public ObservableCollection<NotificationItemViewModel> Items { get; }

    /// <summary>
    /// Gets a value indicating whether the account has no notifications.
    /// </summary>
    public bool HasNoNotifications => this.Items.Count == 0;

    /// <summary>
    /// Changes the account whose notifications are displayed.
    /// </summary>
    /// <param name="account">Newly active account.</param>
    public void SelectAccount(Member? account)
    {
        if (this._account is not null)
        {
            this._account.CardNotificationReceived -= this.OnCardNotificationReceived;
        }

        this._account = account;
        if (account is not null)
        {
            account.CardNotificationReceived += this.OnCardNotificationReceived;
        }

        this.Refresh();
    }

    /// <summary>
    /// Loads the active account's recorded notifications.
    /// </summary>
    public void Refresh()
    {
        this.Items.Clear();
        if (this._account is not null)
        {
            foreach (var notification in this._account.Notifications
                         .Select((item, index) => (Item: item, Index: index))
                         .OrderByDescending(entry => entry.Item.At)
                         .ThenByDescending(entry => entry.Index)
                         .Select(entry => entry.Item))
            {
                this.Items.Add(new NotificationItemViewModel(notification));
            }
        }

        this.OnPropertyChanged(nameof(this.HasNoNotifications));
    }

    /// <summary>
    /// Refreshes the pane when the active account receives a recorded card change.
    /// </summary>
    /// <param name="card">Card that changed.</param>
    /// <param name="change">Property that changed.</param>
    private void OnCardNotificationReceived(Card card, string? change)
    {
        if (this.Items.Count != this._account?.Notifications.Count)
        {
            this.Refresh();
        }
    }
}