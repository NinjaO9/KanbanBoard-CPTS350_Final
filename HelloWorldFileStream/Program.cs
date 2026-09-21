// <copyright file="Program.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace HelloWorldFileStream;

/// <summary>
/// Entry Point of Program.
/// </summary>
internal class Program
{
    /// <summary>
    /// Main function.
    /// </summary>
    /// <param name="args">Arguments.</param>
    public static void Main(string[] args)
    {
        do
        {
            Console.WriteLine("Enter the filename to write in: ");
            var fileName = Console.ReadLine();

            Console.WriteLine("Enter the content for the file: ");
            var fileContent = Console.ReadLine();
            if ((fileName != null && fileContent != null) && StreamOutputs.Save(fileContent, fileName) != 1)
            {
                break;
            }

            Console.WriteLine($"An error occured writing to file: \"{fileName}\". Please try again.");
        }
        while (true);
    }
}