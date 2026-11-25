using System.Reflection;
using SpreadsheetEngine;

namespace ExpressionTree;

public class OperatorNodeFactory
{
    private readonly Dictionary<char, (Type type, ushort Precedence, OperatorNode.OperatorAssociativity Associativity)> _operators = new();
    public OperatorNodeFactory()
    {
        TraverseAvailableOperators((op, type) =>
        {
            if (_operators.TryGetValue(op, out var existing))
                throw new InvalidOperationException("Operator " + op +
                                                    " is declared by both " + existing.type.Name +
                                                    " and " + type.Name + ".");
            _operators.Add(op, (type,
                ReadStaticProperty<ushort>(type, "Precedence"),
                ReadStaticProperty<OperatorNode.OperatorAssociativity>(
                    type, "Associativity")));
        });
    }
    private delegate void OnOperator(char op, Type type);
    
    private void TraverseAvailableOperators(OnOperator onOperator)
    {
        // the type declaration of OperatorNode
        Type operatorNodeType = typeof(OperatorNode);
        // iterate over all loaded assemblies
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            // all types that inherit from OperatorNode (LINQ)
            var operatorTypes = assembly.GetTypes().Where(type => type.IsSubclassOf(operatorNodeType) && !type.IsAbstract);
            foreach (var type in operatorTypes)
            {
                onOperator(ReadStaticProperty<char>(type, "Operator"), type);
            }
        }
    }

    private static T ReadStaticProperty<T>(Type type, string name)
    {
        PropertyInfo? property = type.GetProperty(name,
            BindingFlags.Public | BindingFlags.Static);
        if (property is null)
            throw new InvalidOperationException(type.Name +
                                                " has no public static property " + name + ".");
        return (T)property.GetValue(null)!;
    }
    public bool IsOperator(char c)
    {
        return _operators.ContainsKey(c);
    }
    public ushort GetPrecedence(char op)
    {
        return _operators[op].Precedence;
    }
    public OperatorNode.OperatorAssociativity GetAssociativity(char op)
    {
        return _operators[op].Associativity;
    }
    public OperatorNode CreateOperatorNode(char op)
    {
        if (!_operators.TryGetValue(op, out var entry))
            throw new NotSupportedException(
                "Operator " + op.ToString() + " not supported.");
        return (OperatorNode)Activator.CreateInstance(entry.type)!;
    }
}