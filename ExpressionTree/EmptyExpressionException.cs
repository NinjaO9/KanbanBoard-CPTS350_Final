namespace ExpressionTree;

public class MalformedExpressionException : Exception
{
    public MalformedExpressionException()
    {
        
    }
    
    public MalformedExpressionException(string message) : base(message)
    {
        
    }
}