// <copyright file="FeatureFlagQueryException.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.FeatureFlags.Exceptions;

/// <summary>
/// Thrown when the feature flag API cannot be queried or its response cannot be processed.
/// </summary>
public sealed class FeatureFlagQueryException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FeatureFlagQueryException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public FeatureFlagQueryException(string message)
        : base(message)
    {
    }
}
