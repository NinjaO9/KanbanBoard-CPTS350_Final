// <copyright file="ThirdPartyLoginService.cs" company="David Montes ID: 11876023">
// Copyright (c) David Montes ID: 11876023. All rights reserved.
// </copyright>

namespace Final_Exam_Engine;

/// <inheritdoc/>
public class ThirdPartyLoginService : ILoginService
{
    /// <inheritdoc/>
    public Member? Login(string username, string password)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public Member? Register(string username, string password, string email)
    {
        throw new NotImplementedException();
    }
}