// <copyright file="ShuntingYardParser.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace SpreadsheetEngine;

/// <summary>
/// Support class for containing the ShuntingYard parser.
/// </summary>
public static class ShuntingYardParser
{
    /// <summary>
    /// List of delimiters to be considered for tokenization and operators for parsing an expression.
    /// </summary>
#pragma warning disable SA1010
    // Disabling issue here due to conflicts between fixes.
    private static string[] _delimiters = ["+", "-", "(", ")", "*", "/"];
#pragma warning restore SA1010

    /// <summary>
    /// Takes a string, and tokenizes it according to the built-in delimiters.
    /// </summary>
    /// <param name="input">String to tokenize.</param>
    /// <returns>List of tokens from the input.</returns>
    public static string[] Tokenize(string input)
    {
        // We will treat parsing the expression itself as a sliding window problem.
        int beginSubstring = 0, endSubstring = 0;
        var tokens = new List<string>();

        while (beginSubstring < input.Length && endSubstring < input.Length)
        {
            // If the pointer isn't an operator (is a letter or a digit), continue growing the window until we find an operator. We also have a specific check for the dot, as it can symbolize a floating point.
            if (!_delimiters.Contains(input[endSubstring].ToString()))
            {
                endSubstring++;
                continue;
            }

            HandleSubstringParse();
            tokens.Add(input[endSubstring].ToString());
            beginSubstring = ++endSubstring;
        }

        HandleSubstringParse();

        return tokens.ToArray();

        // Local function to help reduce redundancy in method. Parses a substring of Expression starting at beginSubstring, and ending at endSubstring.
        void HandleSubstringParse()
        {
            // Should only be possible if there are two unary operators next to each other, or the expression begins with a unary operator.
            if (beginSubstring == endSubstring)
            {
                return; // I did not remember to delete the temporary throw
            }

            var substring = input.Substring(beginSubstring, endSubstring - beginSubstring);
            substring = string.Concat(substring.Where(c => !char.IsWhiteSpace(c)));
            if (substring != string.Empty)
            {
                tokens.Add(substring);
            }
        }
    }

    /// <summary>
    /// Converts a list of tokens into postfix ordering.
    /// </summary>
    /// <param name="tokens">List of tokens to be converted to postfix.</param>
    /// <returns>List of tokens in postfix order.</returns>
    /// <exception cref="Exception">Exception for invalid expressions due to parenthesis or operators.</exception>
    public static string[] ConvertToPostfix(string[] tokens)
    {
        var operators = new Stack<string>();
        var postFixTokens = new List<string>();

        foreach (var token in tokens)
        {
            if (_delimiters.Contains(token))
            {
                if (token == "(")
                {
                    operators.Push(token);
                    continue;
                }

                if (token == ")")
                {
                    bool foundOpenParenthesis = false;
                    while (operators.TryPop(out var topOperator))
                    {
                        if (topOperator == "(")
                        {
                            foundOpenParenthesis = true;
                            break;
                        }

                        postFixTokens.Add(topOperator);
                    }

                    if (!foundOpenParenthesis)
                    {
                        throw new Exception("Unmatched parenthesis in operation.");
                    }

                    continue;
                }

                while (operators.TryPeek(out var topOperator) && CheckIfTokenIsOperator(topOperator) && DerivePrecedence(topOperator) <= DerivePrecedence(token))
                {
                    topOperator = operators.Pop();
                    postFixTokens.Add(topOperator);
                }

                operators.Push(token);
                continue;
            }

            postFixTokens.Add(token);
        }

        while (operators.TryPop(out var topOperator))
        {
            if (topOperator == "(")
            {
                throw new Exception("Unmatched parenthesis in operation.");
            }

            postFixTokens.Add(topOperator);
        }

        return postFixTokens.ToArray();
    }

    /// <summary>
    /// Checks if a provided token is an operator.
    /// </summary>
    /// <param name="token">The token to be checked.</param>
    /// <returns>Boolean based on if a provided token is an operator.</returns>
    public static bool CheckIfTokenIsOperator(string token)
    {
        List<string> operations = new List<string>(["+", "-", "/", "*"]);
        return operations.Contains(token);
    }

    /// <summary>
    /// Derives the precedence of a given operator.
    /// </summary>
    /// <param name="operation">Operation to be preformed on two nodes.</param>
    /// <returns>Integer value of precedence.</returns>
    /// <exception cref="Exception">Throws when an unsupported operator is supplied.</exception>
    private static int DerivePrecedence(string operation)
    {
        return operation switch
        {
            "+" => 4,
            "-" => 4,
            "*" => 3,
            "/" => 3,
            _ => 999
        };
    }
}