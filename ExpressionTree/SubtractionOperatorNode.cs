// <copyright file="SubtractionOperatorNode.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using ExpressionTree;

namespace SpreadsheetEngine;

/// <inheritdoc />
internal class SubtractionOperatorNode : OperatorNode
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SubtractionOperatorNode"/> class.
    /// Subtraction node, preforming subtraction on left and right values.
    /// </summary>
    /// <param name="left">Node to the left of *this* operator node.</param>
    /// <param name="right">Node to the right of *this* operator node.</param>
    public SubtractionOperatorNode(char symbol, int precedence, OperatorAssociativity associativity)
        : base( symbol, precedence, associativity)
    {
    }

    /// <inheritdoc/>
    public override double Evaluate()
    {
        return (this.Left?.Evaluate() ?? 0) - (this.Right?.Evaluate() ?? 0);
    }
}