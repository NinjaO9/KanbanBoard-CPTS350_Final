// <copyright file="BoardFactory.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using Final_Exam_Engine.BoardTemplates;

namespace Final_Exam_Engine;

/// <summary>
/// Card Factory to handle the creation of Cards.
/// </summary>
public class BoardFactory
{
    /// <summary>
    /// Supported card types.
    /// </summary>
    private readonly Dictionary<string, Type> _templateTypes = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="BoardFactory"/> class.
    /// </summary>
    public BoardFactory()
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var boardTemplateTypes = assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(BoardTemplate)) && !type.IsAbstract);

            foreach (var type in boardTemplateTypes)
            {
                var name = type.Name;

                if (!this._templateTypes.TryAdd(name, type))
                {
                    throw new InvalidOperationException($"Duplicate card type: {name}");
                }
            }
        }
    }

    /// <summary>
    /// Handles the creation of a board.
    /// </summary>
    /// <param name="typeName">Type of the board to create.</param>
    /// <param name="creator">Creator of this board.</param>
    /// <param name="title">Title of this board.</param>
    /// <returns>Instance of the card requested.</returns>
    /// <exception cref="NotSupportedException">Board that is not available to be created.</exception>
    public Board CreateBoard(string typeName, Member creator, string title)
    {
        if (!this._templateTypes.TryGetValue(typeName, out var type))
        {
            throw new NotSupportedException($"Board template type {typeName} is not supported.");
        }

        var template = (BoardTemplate)Activator.CreateInstance(type)!;

        return new Board(template, creator, title);
    }

    /// <summary>
    /// Checks if a board type is loaded and supported.
    /// </summary>
    /// <param name="typeName">Type of the board to create.</param>
    /// <returns>Boolean on if the board is supported.</returns>
    public bool IsSupported(string typeName)
    {
        return this._templateTypes.ContainsKey(typeName);
    }

    /// <summary>
    /// Returns list of all available board types.
    /// </summary>
    /// <returns>All available board types.</returns>
    public IEnumerable<string> GetAvailableBoardTypes()
    {
        return this._templateTypes.Keys;
    }
}