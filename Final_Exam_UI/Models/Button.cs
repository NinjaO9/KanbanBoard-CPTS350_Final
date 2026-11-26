// <copyright file="Button.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Windows.Input;

namespace Final_Exam_UI.Models;

public record Button(string label, ICommand Command);