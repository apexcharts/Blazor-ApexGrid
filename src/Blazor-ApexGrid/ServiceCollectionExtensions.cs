using Blazor_ApexGrid;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registers Blazor-ApexGrid's settings.</summary>
public static class ApexGridServiceCollectionExtensions
{
    /// <summary>
    /// Sets the license key for every <c>ApexGrid</c> in the app, and registers the
    /// <see cref="ApexGridOptions"/> as a singleton. Equivalent to <see cref="ApexGrid.Configure"/>.
    /// </summary>
    /// <example>
    /// <code>
    /// builder.Services.AddApexGrid(options =>
    /// {
    ///     options.LicenseKey = builder.Configuration["ApexGrid:LicenseKey"];
    /// });
    /// </code>
    /// </example>
    public static IServiceCollection AddApexGrid(
        this IServiceCollection services, Action<ApexGridOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        var options = new ApexGridOptions();
        configure?.Invoke(options);
        ApexGrid.Configure(options);
        services.AddSingleton(options);
        return services;
    }
}
