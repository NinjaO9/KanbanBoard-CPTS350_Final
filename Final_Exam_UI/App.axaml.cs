// <copyright file="App.axaml.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Final_Exam_Engine;
using Final_Exam_UI.ViewModels;
using Final_Exam_UI.Views;

namespace Final_Exam_UI;

/// <inheritdoc />
public partial class App : Application
{
    /// <inheritdoc />
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <inheritdoc />
    public override void OnFrameworkInitializationCompleted()
    {
        if (this.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var controller = new ApplicationController();
            var currentMember = new Member("David", "goon@example.com", "hash");
            controller.CurrentMember = currentMember;
            controller.Members.AddRange(
            [
                currentMember,
                new Member("Quagmire", "quagmire@example.com", "hash"),
                new Member("Joe", "joe@example.com", "hash"),
                new Member("Peter", "peter@example.com", "hash"),
                new Member("Horse", "horse@example.com", "hash"),
            ]);

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(controller),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}