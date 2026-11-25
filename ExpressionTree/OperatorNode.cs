// <copyright file="OperatorNode.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

/// <summary>
/// A type of <see cref="Node"/> that contains some operator (+, -, /, *).
/// </summary>
public abstract class OperatorNode : Node
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OperatorNode"/> class.
    /// </summary>
    /// <param name="precedence">The precedence of this operator.</param>
    public OperatorNode(char symbol, int precedence, OperatorAssociativity associativity)
    {
        this.Precedence = precedence;
    }

    //public bool OperatorAssociativity;

    /// <summary>
    /// Gets the precedence of this operator node's operator.
    /// </summary>
    public int Precedence { get; private set; }
    
    public OperatorAssociativity Associativity { get; set; }

    /// <summary>
    /// Gets left child node of *this* node.
    /// </summary>
    public Node? Left { get; set; }

    /// <summary>
    /// Gets right child node of *this* node.
    /// </summary>
    public Node? Right { get; set; }

    /// <summary>
    /// Evaluates the children to the left and right of this node by calling their Evaluate functions.
    /// </summary>
    /// <returns>The result of the operation stored in this node.</returns>
    public abstract override double Evaluate();

    public enum OperatorAssociativity
    {
        Left,
        Right
    }
}