// <copyright file="ConstantNode.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

/// <summary>
/// A type of <see cref="Node"/> that contains some double value.
/// </summary>
internal class ConstantNode : Node
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConstantNode"/> class.
    /// </summary>
    /// <param name="value">Value to be assigned to this node.</param>
    public ConstantNode(double value)
    {
        this.Value = value;
    }

    /// <summary>
    /// Gets value of the current ConstantNode.
    /// </summary>
    public double Value { get; private set; }

    /// <summary>
    /// Evaluates this node by returning the value of it.
    /// </summary>
    /// <returns>The value of the constant contained within this Node.</returns>
    public override double Evaluate()
    {
        return this.Value;
    }
}