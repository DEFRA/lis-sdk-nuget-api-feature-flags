// <copyright file="FeatureFlagStatus.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.FeatureFlags.Models;

/// <summary>
/// The status of a single feature flag.
/// </summary>
public class FeatureFlagStatus
{
    /// <summary>
    /// Gets the name of the flag.
    /// </summary>
    public required string FlagName { get; init; }

    /// <summary>
    /// Gets a value indicating whether the flag is enabled.
    /// </summary>
    public required bool FlagEnabled { get; init; }

    /// <summary>
    /// Gets a value indicating whether the flag was retrieved successfully.
    /// </summary>
    public required bool Success { get; init; }
}
