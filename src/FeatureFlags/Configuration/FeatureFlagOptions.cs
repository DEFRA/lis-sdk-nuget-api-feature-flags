// <copyright file="FeatureFlagOptions.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.FeatureFlags.Configuration;

/// <summary>
/// Options for connecting to the feature flag API.
/// </summary>
public class FeatureFlagOptions
{
    private const int DefaultCacheTimeoutSeconds = 1800;

    /// <summary>
    /// Gets or sets the API key sent in the <c>x-api-key</c> header.
    /// </summary>
    public required string ApiKey { get; set; }

    /// <summary>
    /// Gets or sets the base URL of the feature flag API.
    /// </summary>
    public required string BaseUrl { get; set; }

    /// <summary>
    /// Gets or sets the environment to evaluate flags for, such as <c>dev</c> or <c>prod</c>.
    /// </summary>
    public required string EnvironmentName { get; set; }

    /// <summary>
    /// Gets or sets the name of the product to evaluate flags for.
    /// </summary>
    public required string ProductName { get; set; }

    /// <summary>
    /// Gets or sets how long, in seconds, flag values are cached. Defaults to 1800; must be at least 30.
    /// </summary>
    public int CacheTimeoutSeconds { get; set; } = DefaultCacheTimeoutSeconds;

    // ReSharper disable once ConvertClosureToMethodGroup
    internal Func<Guid> CorrelationIdValueFactory { get; private set; } = () => Guid.NewGuid();

    /// <summary>
    /// Sets the factory that supplies the correlation ID sent with each request. When not set, a new GUID is generated per request.
    /// </summary>
    /// <param name="valueFactory">The factory that returns the correlation ID.</param>
    /// <returns>The same options instance, for chaining.</returns>
    public FeatureFlagOptions WithCorrelationId(Func<Guid> valueFactory)
    {
        CorrelationIdValueFactory = valueFactory ?? throw new ArgumentNullException(nameof(valueFactory));
        return this;
    }
}
