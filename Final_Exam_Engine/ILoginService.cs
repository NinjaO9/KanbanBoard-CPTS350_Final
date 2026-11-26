// <copyright file="ILoginService.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine;

/// <summary>
/// Interface to handle login and sign out.
/// </summary>
public interface ILoginService
{
    /// <summary>
    /// Logs the user into the application.
    /// </summary>
    /// <param name="username">Input username by the user.</param>
    /// <param name="password">Input password by the user.</param>
    /// <returns>The member that signed in, if successful.</returns>
    public Member? Login(string username, string password);

    /// <summary>
    /// Handles registering a new user.
    /// </summary>
    /// <param name="username">Input username by the user.</param>
    /// <param name="password">Input password by the user.</param>
    /// <param name="email">Input email by the user.</param>
    /// <returns>The newly created member, if successful.</returns>
    public Member? Register(string username, string password, string email);
}