namespace Blazor_ApexGrid_Enterprise;

/// <summary>
/// The apex-grid-enterprise feature modules this package bundles. An enterprise grid gets only
/// the modules the app selects (see <see cref="ApexGridEnterpriseOptions.Modules"/>); a property
/// whose module is not selected is ignored, as in apex-grid-enterprise.
/// </summary>
[Flags]
public enum ApexGridEnterpriseModules
{
    /// <summary>No feature modules: the grid has the community features, XLSX export and the watermark.</summary>
    None = 0,

    /// <summary><c>aggregationModule</c>: <c>Aggregations</c> and <c>GetAggregationsAsync</c>.</summary>
    Aggregation = 1,

    /// <summary><c>groupingModule</c>: <c>GroupBy</c> row grouping with group subtotals.</summary>
    Grouping = 2,

    /// <summary><c>pivotModule</c>: <c>Pivot</c>.</summary>
    Pivot = 4,

    /// <summary><c>totalRowModule</c>: <c>TotalRow</c> and <c>GetTotalsAsync</c>.</summary>
    TotalRow = 8,

    /// <summary><c>rangeSelectionModule</c>: cell range selection, the fill handle, and range copy and paste.</summary>
    RangeSelection = 16,

    /// <summary><c>contextMenuModule</c>: the right-click and header kebab menu.</summary>
    ContextMenu = 32,

    /// <summary>Every declarative module above. The default.</summary>
    All = Aggregation | Grouping | Pivot | TotalRow | RangeSelection | ContextMenu,
}

/// <summary>Settings shared by every enterprise grid in the app.</summary>
public class ApexGridEnterpriseOptions
{
    /// <summary>
    /// The license key (<c>APEX-...</c>). Until a Premium (or higher) key is set the grids keep
    /// working but render a trial watermark, which is for evaluation only.
    /// </summary>
    public string? LicenseKey { get; set; }

    /// <summary>The feature modules to opt into. Default: <see cref="ApexGridEnterpriseModules.All"/>.</summary>
    public ApexGridEnterpriseModules Modules { get; set; } = ApexGridEnterpriseModules.All;
}

/// <summary>
/// The license key and the feature modules for every <c>ApexGridEnterprise</c> in the app.
/// </summary>
/// <remarks>
/// Set both once at startup, in Program.cs, before the first enterprise grid renders: either here
/// or through <c>builder.Services.AddApexGridEnterprise(...)</c>, which sets the same values. The
/// first enterprise grid on a page opts apex-grid-enterprise into the modules, registers
/// <c>&lt;apex-grid-enterprise&gt;</c> and calls <c>ApexGridEnterprise.setLicense(key)</c>; every
/// grid that renders later applies a key that changed since.
/// <para>
/// Licensing is offline: there are no network calls and nothing is blocked. Each enterprise grid
/// renders the trial watermark until a valid Premium (or higher) key is set: with no key, a key
/// that fails its signature check or whose subscription has ended, and (from apex-grid-enterprise
/// 0.11.1) a valid Pro or Community key, whose plan does not include ApexGrid Enterprise. A key
/// that is set but cannot be used logs a console error that says why, and a valid key on a lower
/// plan logs one console warning naming its plan. Community <c>ApexGrid</c> components on the same
/// page never show the watermark; the key is page-wide, so it covers them too.
/// </para>
/// </remarks>
public static class ApexGridEnterprise
{
    /// <summary>The license key set with <see cref="SetLicense"/>, or <c>null</c>.</summary>
    public static string? LicenseKey { get; private set; }

    /// <summary>The feature modules the grids opt into. Default: all of them.</summary>
    public static ApexGridEnterpriseModules Modules { get; private set; } = ApexGridEnterpriseModules.All;

    /// <summary>
    /// Sets the license key; a Premium (or higher) key removes the trial watermark. Call it in
    /// Program.cs. The key is page-wide, so it is also Blazor-ApexGrid's key
    /// (<c>Blazor_ApexGrid.ApexGrid.SetLicense</c>) for the community grids; the page applies it
    /// once.
    /// </summary>
    /// <example>
    /// <code>
    /// // in Program.cs
    /// ApexGridEnterprise.SetLicense(builder.Configuration["ApexGrid:LicenseKey"]);
    /// </code>
    /// </example>
    public static void SetLicense(string? key)
    {
        LicenseKey = string.IsNullOrWhiteSpace(key) ? null : key.Trim();
        // a missing key here never clears one the app gave Blazor-ApexGrid directly
        if (LicenseKey is not null) Blazor_ApexGrid.ApexGrid.SetLicense(LicenseKey);
    }

    /// <summary>
    /// Selects the feature modules the grids opt into. Modules are registered with the element when
    /// the first enterprise grid on a page renders, so call this in Program.cs; a selection made
    /// later adds modules for the grids created after it and cannot remove one.
    /// </summary>
    public static void UseModules(ApexGridEnterpriseModules modules) => Modules = modules;

    /// <summary>Applies <paramref name="options"/>: its key and its modules.</summary>
    public static void Configure(ApexGridEnterpriseOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        SetLicense(options.LicenseKey);
        UseModules(options.Modules);
    }

    // the module ids the interop module maps to apex-grid-enterprise's module objects
    internal static string[] ModuleIds(ApexGridEnterpriseModules modules)
    {
        var ids = new List<string>();
        if (modules.HasFlag(ApexGridEnterpriseModules.Aggregation)) ids.Add("aggregation");
        if (modules.HasFlag(ApexGridEnterpriseModules.Grouping)) ids.Add("grouping");
        if (modules.HasFlag(ApexGridEnterpriseModules.Pivot)) ids.Add("pivot");
        if (modules.HasFlag(ApexGridEnterpriseModules.TotalRow)) ids.Add("totalRow");
        if (modules.HasFlag(ApexGridEnterpriseModules.RangeSelection)) ids.Add("rangeSelection");
        if (modules.HasFlag(ApexGridEnterpriseModules.ContextMenu)) ids.Add("contextMenu");
        return ids.ToArray();
    }
}
