// CptS 321: Expression Tree Code Demo of how NOT to code your assignments
// Problems and solutions of this code will be discussed in class
// Note that if you submit this code you will not get ANY points for the assignments

using System.Runtime.CompilerServices;
using SpreadsheetEngine;

namespace ExpressionTree
{
	public class Expression
	{
        
        public int EvaluationCount = 0;
        public double LastResult = 0;
        public string LastExpression = "";
        public bool UseAdvancedCalculation = true;

        private Node _root;
        
        private OperatorNodeFactory _operatorFactory;

		private Dictionary<string, double> _variables = new();

		/// <summary>
		/// Initializes a new instance of the <see cref="Expression"/> class.
		/// </summary>
		public Expression(string expression)
		{
            _operatorFactory = new OperatorNodeFactory();
			LastExpression = expression;
            _root = Compile(expression);
		}

		private Node Compile(string s)
		{
			if (string.IsNullOrEmpty(s))
            {
                throw new MalformedExpressionException("Error: An empty expression cannot be compiled.");
            }

            // Check for extra parentheses and get rid of them, e.g. (((((2+3)-(4+5)))))
            if ('(' == s[0])
            {
                int parenthesisCounter = 1;
                for (int characterIndex = 1; characterIndex < s.Length; characterIndex++)
                {
                    // if open parenthesis increment a counter
                    if ('(' == s[characterIndex])
                    {
                        parenthesisCounter++;
                    }
                    // if closed parenthesis decrement the counter
                    else if (')' == s[characterIndex])
                    {
                        parenthesisCounter--;
                        // if the counter is 0 check where we are
                        if (0 == parenthesisCounter)
                        {
                            if (characterIndex != s.Length - 1)
                            {
                                // if we are not at the end, then get out (there are no extra parentheses)
                                break;
                            }
                            else
                            {
                                // Else get rid of the outer most parentheses and start over
                                return Compile(s.Substring(1, s.Length - 2));
                            }
                        }
                    }
                }
            }
            
            // define the operators we want to look for 
            char[] operators = { '+', '-', '*', '/', '^' };
            foreach (char op in operators)
            {
                Node? n = Compile(s, op);
                if (n != null) return n;
            }

            // what can we see here?  
            // a constant 
            if (double.TryParse(s, out double number))
            {
                // We need a ConstantNode
                return new ConstantNode(number);
            }
            // or variable
            else
            {
                // We need a VariableNode
                return new VariableNode(s);
            }
		}

        private Node? Compile(string expression, char op)
        {
            // track the parentheses
            int parenthesisCounter = 0;
            // iterate from back to front
            for (int expressionIndex = expression.Length - 1; expressionIndex >= 0; expressionIndex--)
            {
                // if closed parenthesis Increment the counter
                if (')' == expression[expressionIndex])
                {
                    parenthesisCounter++;
                }
                // if open parenthesis Decrement the counter
                else if ('(' == expression[expressionIndex])
                {
                    parenthesisCounter--;
                }
                // if the counter is at 0 and we have the operator that we are looking for
                if (0 == parenthesisCounter && op == expression[expressionIndex])
                {
                    // build an operator node
                    OperatorNode operatorNode = this._operatorFactory.CreateOperatorNode(expression[expressionIndex]);
                    // and start over with the left and right sub-expressions
                    operatorNode.Left = Compile(expression.Substring(0, expressionIndex));
                    operatorNode.Right = Compile(expression.Substring(expressionIndex + 1));
                    return operatorNode;
                }
            }

            // if the counter is not at 0 something was off
            if (parenthesisCounter != 0)
            {
                // throw a general exception
                throw new Exception();
            }
            // we did not find the operator
            return null;
        }

		// Precondition: n is non-null
		private double Evaluate(Node node)
		{
            // try to evaluate the node as a constant
            if (node is ConstantNode constantNode)
			{
				return constantNode.Value;
			}
            
            // as a variable
            if (node is VariableNode variableNode)
			{
				return _variables[variableNode.Variable];
			}

			// it is an operator node if we came here
			if (node is OperatorNode operatorNode)
			{
                node.Evaluate();
            }

			throw new NotSupportedException();
		}

        public double Evaluate()
        {
            EvaluationCount++;
            double result;
            if (UseAdvancedCalculation)
                result = Evaluate(_root);
            else
                result = Evaluate(_root);
            LastResult = result;
            Console.WriteLine("Evaluation finished.");
            return result;
        }

        public void SetVariable(string name, double value)
        {
            _variables[name] = value;
        }
	}
}

