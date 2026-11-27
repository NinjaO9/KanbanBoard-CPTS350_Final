// <copyright file="CardFactory.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

using System.Reflection;
using Final_Exam_Engine.Cards;

namespace Final_Exam_Engine;

/// <summary>
/// Card Factory to handle the creation of Cards.
/// </summary>
public class CardFactory
{
    /// <summary>
    /// Supported card types.
    /// </summary>
    private readonly Dictionary<string, Type> _cardTypes = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="CardFactory"/> class.
    /// </summary>
    public CardFactory()
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var cardTypes = assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(Card)) && !type.IsAbstract);

            foreach (var type in cardTypes)
            {
                var name = type.Name;

                if (!this._cardTypes.TryAdd(name, type))
                {
                    throw new InvalidOperationException($"Duplicate card type: {name}");
                }
            }
        }
    }

    /// <summary>
    /// Handles the creation of a card.
    /// </summary>
    /// <param name="typeName">Type of the card to create.</param>
    /// <param name="creator">Creator of this card.</param>
    /// <param name="title">Title of this card.</param>
    /// <param name="description">Description of this card.</param>
    /// <returns>Instance of the card requested.</returns>
    /// <exception cref="NotSupportedException">Card that is not available to be created.</exception>
    public Card CreateCard(string typeName, Member creator, string title, string description = "")
    {
        if (!this._cardTypes.TryGetValue(typeName, out var type))
        {
            throw new NotSupportedException($"Card type {typeName} is not supported.");
        }

        return (Card)Activator.CreateInstance(type, creator, title, description)!;
    }

    /// <summary>
    /// Checks if a card type is loaded and supported.
    /// </summary>
    /// <param name="typeName">Type of the card to create.</param>
    /// <returns>Boolean on if the card is supported.</returns>
    public bool IsSupported(string typeName)
    {
        return this._cardTypes.ContainsKey(typeName);
    }

    /// <summary>
    /// Returns list of all available card types.
    /// </summary>
    /// <returns>All available card types.</returns>
    public IEnumerable<string> GetAvailableCardTypes()
    {
        return this._cardTypes.Keys;
    }

    /// <summary>
    /// Reads static property of a card type.
    /// </summary>
    /// <param name="type">Type of the card to be created.</param>
    /// <param name="name">Name of the property to be searched for.</param>
    /// <typeparam name="T">Type of the expected property.</typeparam>
    /// <returns>Value of the property, if found.</returns>
    /// <exception cref="InvalidOperationException">Property does not exist.</exception>
    private static T ReadStaticProperty<T>(Type type, string name)
    {
        var property = type.GetProperty(name, BindingFlags.Public | BindingFlags.Static);

        if (property is null)
        {
            throw new InvalidOperationException($"{type.Name} has no static property {name}.");
        }

        return (T)property.GetValue(null)!;
    }
}