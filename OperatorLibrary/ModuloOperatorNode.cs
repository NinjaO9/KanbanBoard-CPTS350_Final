using SpreadsheetEngine;

namespace OperatorLibrary;

public sealed class ModuloOperatorNode : OperatorNode
{
    public ModuloOperatorNode()
        : base('%', 6, OperatorAssociativity.Left) { }

    public override double Evaluate()
    {
        return Left.Evaluate() % Right.Evaluate();
    }
}