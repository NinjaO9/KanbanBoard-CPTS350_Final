// <copyright file="Node.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

/// <summary>
/// Abstract class that generalizes all node types so that the tree can contain them.
/// </summary>
public abstract class Node
{
    /// <summary>
    /// Evaluates this node to find its value with respect to the node type.
    /// </summary>
    /// <returns>Evaluated value of this node.</returns>
    public abstract double Evaluate();
}