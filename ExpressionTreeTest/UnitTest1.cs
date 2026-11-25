using SpreadsheetEngine;

namespace ExpressionTreeTest;

public class ShuntingYardTest
{

    [TestCase("2+3", new[] { "2", "3", "+" })]
    // [TestCase("2*3*7", "2 3 7 * *")]
    // [TestCase("3+9", "3 9 +")]
    public void TestExecute(string expression, string[] expected)
    {
        string[] tokens = ShuntingYardParser.Tokenize(expression);
        string[] res = ShuntingYardParser.ConvertToPostfix(tokens);
        Assert.That(res, Is.EqualTo(expected));
    }
}