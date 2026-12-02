// <copyright file="FeatureFlagParameterException.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.FeatureFlags.Exceptions;

/// <summary>
/// Thrown when a parameter or the correlation ID supplied to the feature flag service is invalid.
/// </summary>
public sealed class FeatureFlagParameterException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FeatureFlagParameterException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public FeatureFlagParameterException(string message)
        : base(message)
    {
    }
}
