// <copyright file="Angle.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace InClassExercise2;

/// <summary>
/// Angle class that can swap between radians and degrees.
/// </summary>
public class Angle
{
    private readonly bool _mode;
    private float _degree;
    private float _radian;

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> class.
    /// </summary>
    /// <param name="degree">value of angle.</param>
    /// <param name="m">mode of which the angle is given (default is). </param>
    public Angle(float degree, Mode m = Mode.Degrees)
    {
        if (m == Mode.Radians)
        {
            this._radian = degree;
            this._degree = (this._radian * 180) / float.Pi;
        }
        else
        {
            this._degree = degree;
            this._radian = (degree * float.Pi) / 180;
        }

        this._mode = m == Mode.Degrees;
    }

    /// <summary>
    /// Determines the mode of which internal functions are ran, can be passed by the user.
    /// </summary>
    public enum Mode
    {
        /// <summary>
        /// Degrees
        /// </summary>
        Degrees,

        /// <summary>
        /// Radians
        /// </summary>
        Radians,
    }

    /// <summary>
    /// Gets or sets degree value of angle.
    /// </summary>
    public float Degree { get => this._degree; set => this._degree = value; }

    /// <summary>
    /// Gets or sets radian value of angle.
    /// </summary>
    public float Radian { get => this._radian; set => this._radian = value; }

    /// <summary>
    /// Prints the stored angle in its respective mode.
    /// </summary>
    public void PrintAngle()
    {
        Console.WriteLine(this._mode ? $"Degrees: {this.Degree}" : $"Radians: {this.Radian}");
    }
}