// <copyright file="Button.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Windows.Input;

namespace Final_Exam_UI.Models;

/// <summary>
/// Basic button for the side pane to use.
/// </summary>
/// <param name="Label">The label that gets shown to the user.</param>
/// <param name="Command">The underlying command that runs when the label is pressed.</param>
public record Button(string Label, ICommand Command);