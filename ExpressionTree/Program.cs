// CptS 321: Expression Tree Code Demo of how NOT to code your assignments
// Problems and solutions of this code will be discussed in class
// Note that if you submit this code you will not get ANY points for the assignments

namespace ExpressionTree
{
    internal static class Program
    {
        private static void Main()
        {
            Console.WriteLine("Expression tree demo. Type 'quit' to exit.");
            while (true)
            {
                Console.Write("Enter expression: ");
                string? input = Console.ReadLine();
                if (input is null || input.Trim().Equals("quit", StringComparison.OrdinalIgnoreCase))
                    break;
                try
                {
                    Expression exp = new Expression(input);
                    Console.WriteLine("Result: " + exp.Evaluate());
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.GetType().Name + " - " + ex.Message);
                }
            }
        }
    }
}