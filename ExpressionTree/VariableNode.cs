// <copyright file="VariableNode.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

/// <summary>
/// A type of <see cref="Node"/> that contains a variable in a given expression.
/// </summary>
internal class VariableNode : Node
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VariableNode"/> class.
    /// </summary>
    /// <param name="variableName">Name of the variable this node stores.</param>
    public VariableNode(string variableName)
    {
        this.Variable = variableName;
        this.Value = 0;
    }

    /// <summary>
    /// Gets name of the variable that this Node maps to.
    /// </summary>
    public string Variable { get; private set; }

    /// <summary>
    /// Gets or sets the value associated with the variable node of name <see cref="Variable"/>.
    /// </summary>
    public double Value { get; set; }

    /// <summary>
    /// Resolves the variable to the value of the variable.
    /// </summary>
    /// <returns>The value mapped to the variable.</returns>
    public override double Evaluate()
    {
        return this.Value;
    }
}