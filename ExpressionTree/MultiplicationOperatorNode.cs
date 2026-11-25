// <copyright file="MultiplicationOperatorNode.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using ExpressionTree;

namespace SpreadsheetEngine;

/// <inheritdoc />
internal class MultiplicationOperatorNode : OperatorNode
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MultiplicationOperatorNode"/> class.
    /// Multiplication node, preforming multiplication on left and right values.
    /// </summary>
    /// <param name="left">Node to the left of *this* operator node.</param>
    /// <param name="right">Node to the right of *this* operator node.</param>
    public MultiplicationOperatorNode(char symbol, int precedence, OperatorAssociativity associativity)
        : base(symbol, precedence, associativity)
    {
    }

    /// <inheritdoc/>
    public override double Evaluate()
    {
        return (this.Left?.Evaluate() ?? 0) * (this.Right?.Evaluate() ?? 0);
    }
}