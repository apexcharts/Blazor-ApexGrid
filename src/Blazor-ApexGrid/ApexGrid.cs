namespace Blazor_ApexGrid;

/// <summary>Settings shared by every grid in the app.</summary>
public class ApexGridOptions
{
    /// <summary>
    /// The ApexCharts license key (<c>APEX-...</c>), the same key every Apex product on the page
    /// reads. The grid works the same without one.
    /// </summary>
    public string? LicenseKey { get; set; }
}

/// <summary>The license key for every <c>ApexGrid</c> in the app.</summary>
/// <remarks>
/// Set it once at startup, in Program.cs, before the first grid renders: either here or through
/// <c>builder.Services.AddApexGrid(...)</c>, which sets the same value. The first grid on a page
/// calls apex-grid's <c>ApexGrid.setLicense(key)</c> before it initializes; every grid that renders
/// later applies a key that changed since.
/// <para>
/// The grid needs no key and nothing changes on the page without one. A page with no key on a
/// production host (never localhost or another development host) logs one console line pointing at
/// the Community key, free for individuals and small organizations:
/// https://apexcharts.com/community-key/. The line also says that from the next major version of
/// apex-grid a keyless production page shows a small ApexCharts badge, which any license key
/// (a free Community key included) removes. Setting any license key silences the line. The key is
/// page-wide: Blazor-ApexGrid-Enterprise grids on the same page read it too.
/// </para>
/// </remarks>
public static class ApexGrid
{
    /// <summary>The license key set with <see cref="SetLicense"/>, or <c>null</c>.</summary>
    public static string? LicenseKey { get; private set; }

    /// <summary>Sets the license key for every grid in the app. Call it in Program.cs.</summary>
    /// <example>
    /// <code>
    /// // in Program.cs
    /// ApexGrid.SetLicense(builder.Configuration["ApexGrid:LicenseKey"]);
    /// </code>
    /// </example>
    public static void SetLicense(string? key) => LicenseKey = string.IsNullOrWhiteSpace(key) ? null : key.Trim();

    /// <summary>Applies <paramref name="options"/>: its license key.</summary>
    public static void Configure(ApexGridOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        SetLicense(options.LicenseKey);
    }
}
