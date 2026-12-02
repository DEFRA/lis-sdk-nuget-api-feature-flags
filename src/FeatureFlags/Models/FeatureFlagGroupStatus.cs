// <copyright file="FeatureFlagGroupStatus.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.FeatureFlags.Models;

/// <summary>
/// The status of a feature flag group and the flags within it.
/// </summary>
public class FeatureFlagGroupStatus
{
    /// <summary>
    /// Gets the name of the group.
    /// </summary>
    public required string GroupName { get; init; }

    /// <summary>
    /// Gets a value indicating whether the group is enabled.
    /// </summary>
    public required bool GroupEnabled { get; init; }

    /// <summary>
    /// Gets the statuses of the flags within the group.
    /// </summary>
    public IReadOnlyList<FeatureFlagStatus> Features { get; init; } = [];

    /// <summary>
    /// Gets a value indicating whether the group was retrieved successfully.
    /// </summary>
    public required bool Success { get; init; }
}
