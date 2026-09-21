// <copyright file="AngleStruct.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace InClassExercise2;

/// <summary>
/// Stores angle value in both degrees and radians.
/// </summary>
public struct AngleStruct
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AngleStruct"/> struct.
    /// </summary>
    /// <param name="radian">value of angle in radians.</param>
    /// <param name="degree">value of angle in degrees.</param>
    public AngleStruct(float radian, float degree)
    {
        this.Radians = radian;
        this.Degrees = degree;
    }

    /// <summary>
    /// Gets or sets value of angle in radians.
    /// </summary>
    public float Radians { get; set; }

    /// <summary>
    /// Gets or sets value of angle in degrees.
    /// </summary>
    public float Degrees { get; set; }
}