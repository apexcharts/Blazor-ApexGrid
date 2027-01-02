# Blazor-ApexGrid-Enterprise

The enterprise companion to [Blazor-ApexGrid](https://www.nuget.org/packages/Blazor-ApexGrid): a
Blazor wrapper for [apex-grid-enterprise](https://www.npmjs.com/package/apex-grid-enterprise).
`ApexGridEnterprise<TItem>` extends `ApexGrid<TItem>`, so every community parameter, method and
event works unchanged, and adds:

- **Row grouping** by one or more columns, with collapsible group rows and live subtotals.
- **Aggregations** (sum, avg, min, max, count) per column.
- **A grand-total row** over the whole view.
- **Pivoting** into a cross-tab, with spanning headers, subtotals, a grand total and an
  expandable row tree.
- **Cell range selection** with live statistics, copy, paste and the fill handle.
- **A context menu** on cells and headers, with your own items raising a .NET event.
- **XLSX export** with native number, boolean and date cells, as a download or as bytes.

> **A commercial product.** ApexGrid Enterprise is included in the Premium plan and above, and
> there is no free tier: a Premium license is required whatever your financial resources. Until a
> Premium (or higher) key is set, the grid keeps working but renders a trial watermark, which is
> for evaluation only; a Pro or Community key does not remove it. See [Licensing](#licensing).

## Installation

```bash
dotnet add package Blazor-ApexGrid-Enterprise
```

This brings in `Blazor-ApexGrid` as a NuGet dependency. Nothing else is needed: the scripts are
served from `_content/Blazor-ApexGrid-Enterprise/` and `_content/Blazor-ApexGrid/`. The package
requires license acceptance: installing it means agreeing to the commercial license (see
[Licensing](#licensing)).

## Setup

In `Program.cs`:

```csharp
builder.Services.AddApexGridEnterprise(options =>
{
    options.LicenseKey = builder.Configuration["ApexGrid:LicenseKey"];
});
```

Or, without the service collection:

```csharp
using Blazor_ApexGrid_Enterprise;

ApexGridEnterprise.SetLicense(builder.Configuration["ApexGrid:LicenseKey"]);
```

Set the key before the first enterprise grid renders. The first grid on a page registers the
element and applies the key; a grid that renders later applies a key that changed since.

### Feature modules

apex-grid-enterprise wires a feature in only when its module is selected, and ignores the matching
property otherwise. **This package selects every module it models by default**:
`Aggregation`, `Grouping`, `Pivot`, `TotalRow`, `RangeSelection` and `ContextMenu`. To ship only
some, select them at startup:

```csharp
builder.Services.AddApexGridEnterprise(options =>
{
    options.Modules = ApexGridEnterpriseModules.Grouping | ApexGridEnterpriseModules.Aggregation;
});
// or ApexGridEnterprise.UseModules(...)
```

The modules are registered with the element when the first enterprise grid on a page renders, so
the selection belongs in `Program.cs`. All of them are in the vendored bundle either way; the
selection decides what a grid turns on (range selection and the context menu, for example, are on
by default when their module is selected). XLSX export is part of the grid and needs no module.

## Quick start

```razor
@using Blazor_ApexGrid.Models
@using Blazor_ApexGrid_Enterprise.Components
@using Blazor_ApexGrid_Enterprise.Models

<ApexGridEnterprise TItem="Employee" @ref="grid"
                    Data="employees" Columns="columns" Height="420px"
                    GroupBy="groupBy"
                    Aggregations="aggregations"
                    TotalRow="totalRow"
                    ShowExport="true" ExportFilename="employees"
                    OnRangeChanged="e => sum = e.Stats.Sum" />

@code {
    private ApexGridEnterprise<Employee>? grid;
    private double sum;

    private List<string> groupBy = new() { "department" };
    private readonly GridAggregations aggregations = new()
    {
        { "salary", AggregationFunction.Sum, AggregationFunction.Avg },
    };
    private readonly GridTotalRowConfiguration totalRow = new()
    {
        Aggregations = new() { { "salary", AggregationFunction.Sum } },
    };
}
```

Keys (`GroupBy`, aggregation keys, pivot fields) are the row fields' serialized (camelCase)
names, as `GridColumn.Key` is.

## Features

### Grouping and aggregations

`GroupBy` lists the columns to group by, outermost first. Group headers show a leaf count and the
`Aggregations` computed over the group's filtered leaves. `GroupingOptions.DefaultExpanded` sets
the initial expansion (`true`, `false` or a depth).

Methods: `GetGroupsAsync`, `ExpandGroupAsync(key)`, `CollapseGroupAsync(key)`,
`ToggleGroupAsync(key)`, `ExpandAllGroupsAsync`, `CollapseAllGroupsAsync`, and
`GetAggregationsAsync` for the aggregations over the whole view. `OnGroupExpanded` reports a
toggle, from a click or from the keyboard: on a focused group header Enter and Space toggle it,
ArrowRight expands and ArrowLeft collapses it (mirrored right to left), and Alt+ArrowDown /
Alt+ArrowUp expand and collapse it. Group chevrons are not tab stops, so one Tab leaves the grid.

### Grand-total row

```csharp
TotalRow = new() { Aggregations = new() { { "salary", AggregationFunction.Sum } }, Position = TotalRowPosition.Bottom, Label = "Total" };
```

The row totals the view: it follows filtering, counts rows on other pages and inside collapsed
groups, and leaves group header rows out. A pivot brings its own grand total, so the row is not
added while one is active. `GetTotalsAsync` returns its values.

### Pivot

```csharp
Pivot = new()
{
    Rows = new() { "region" },
    On = new() { "quarter" },
    Values = new() { { "revenue", AggregationFunction.Sum } },
    Options = new() { GrandTotal = PivotGrandTotalPosition.Bottom },
};
```

The distinct values of `On` become columns, generated from the data and recomputed on filter. With
several measures or `On` fields the value columns group under spanning headers. `Options` adds
`Subtotals`, an `Expandable` row tree, and `MaxValueColumns` (200 by default). A pivot wins over
`GroupBy`; set `Pivot` to `null` to restore the original columns. `IsPivotingAsync` says whether one
is active.

### Range selection

On by default: drag across cells, Shift to extend, Ctrl or Cmd to add ranges, Ctrl or Cmd+C to
copy. Paste and the fill handle write only to editable columns (`Editable = true` with `Editing`
on). `RangeSelection="false"` turns it off.

- **Touch.** Press and hold a cell for about a third of a second, then drag to extend the range
  (the grid scrolls at its edges). A tap selects one cell, and a swipe scrolls without touching
  the range.
- **Keyboard.** The arrow keys (and Home/End, Page Up/Down, Ctrl or Cmd+Home/End) collapse the
  range onto the new active cell, and Shift+Arrow extends it. Ranges cover body rows only: moving
  onto a pinned row or a detail panel clears the range.

`OnRangeChanged` reports the bounds and live statistics (count, sum, average, min, max). Each
keyboard move raises it once, as a click does, which on Blazor Server is one round trip per key
press; the event crosses the interop only while a handler is set.
`SelectRangeAsync(from, to)`, `ClearRangeSelectionAsync`, `GetSelectionStatsAsync` and
`GetSelectionBoundsAsync` drive it from code.

### Context menu

A right-click on a cell or header, or a header's kebab button, opens the menu: sort, pin, hide,
copy, and group by on headers. Add your own items; choosing one raises `OnContextMenuItemClick`
with the item id, the column, and for a cell the row and its index in `Data`:

```razor
<ApexGridEnterprise TItem="Employee" Data="employees" Columns="columns"
                    ContextMenu="menu" OnContextMenuItemClick="OnMenu" />

@code {
    private readonly GridContextMenuConfiguration menu = new()
    {
        Items = new()
        {
            new() { Id = "details", Label = "Show details", Target = ContextMenuTargetKind.Cell, SeparatorBefore = true },
        },
    };

    private void OnMenu(GridContextMenuItemClickEventArgs<Employee> e) { /* e.Id, e.Row, e.DataIndex */ }
}
```

`ReplaceDefaultItems = true` shows only your items, and `Enabled = false` turns the menu off.

On Android a long press on a cell opens the menu. With range selection on (the default) it opens
as the finger lifts, since the same press can start a range drag. iOS has no long-press menu to
open it. The menu works for a grid inside a modal `<dialog>` (opened with `showModal()`) or an
open popover: it opens above the dialog, and Escape closes only the menu. Where the browser
supports the Popover
API, the menu sits inside an empty `[data-apex-overlay]` element rather than directly on
`<body>`, so app CSS that styles it needs a descendant selector (`body .apex-grid-context-menu`),
not a child combinator (`body > .apex-grid-context-menu`).

### XLSX export

```csharp
await grid.ExportToXlsxAsync(new() { Filename = "employees", SheetName = "Staff" });   // download
byte[] workbook = await grid.GetXlsxBytesAsync(new() { Source = GridExportSource.All }); // no download
```

With `ShowExport="true"` the toolbar's export menu also offers "Export XLSX", named by
`ExportFilename`.

A pivot exports one header row. Each value column is named by its pivot value first
(`Engineering · Salary (Sum)`, or `AMER · Junior` with two pivot fields), so a spanning header on
screen becomes part of each column's name rather than a row of its own; CSV export names them
the same way. `GridXlsxExportOptions` has no `IncludeGroupHeaders`, so the old repeated names
(`Salary (Sum), Salary (Sum)`) cannot be requested from C#.

### Applying changes

The enterprise parameters apply on change, as `Pagination` does: a change in .NET reaches the grid
after the next render, and only the parameters that changed are applied, so a group the user added
from the context menu stays until `GroupBy` changes in .NET.

## Not modelled

Options that apex-grid-enterprise takes as JavaScript functions cannot cross the interop: the
context menu's `items` function and per-item `run` (use `Items` and `OnContextMenuItemClick`), the
cancellable `apex-context-menu-opening` and `groupExpanding` events, and the export `formatter`.

Not in this release:

- the server-side and infinite row models, which need a JavaScript to .NET `getRows` callback
- the six companion elements: the columns tool panel, the set filter, the status bar, the advanced
  filter builder, the chart panel and the AI panel
- master/detail grids, formulas, integrated charts and the AI toolkit

## One apex-grid core per page

The enterprise bundle carries no apex-grid core and no Lit of its own. Blazor-ApexGrid's core
bundle publishes its core and Lit when it loads, and this package's interop module imports
Blazor-ApexGrid's module before the enterprise bundle, so `<apex-grid-enterprise>` extends the very
`ApexGrid` class registered as `<apex-grid>`. Community `ApexGrid` and `ApexGridEnterprise`
components can share a page in either render order.

This package builds on Blazor-ApexGrid's interop module, which is not a public API, so it depends
on Blazor-ApexGrid within one minor version: 0.2.0 takes `[1.4.0, 1.5.0)`. Each Blazor-ApexGrid
minor release is followed by an enterprise release that takes it; until then NuGet keeps
Blazor-ApexGrid on the minor this package was built against. The enterprise bundle also checks the
core it finds (apex-grid `^5.4.0` for this release) and refuses to load, with an error naming both
versions, rather than run on one it was not built for.

## Licensing

ApexGrid Enterprise is a commercial product, included in the **Premium** plan and above. There is
no free tier: the Community threshold that makes some Apex products free does not apply, and a Premium
license is required whatever your financial resources. Shipping it inside a product you distribute to
customers, or a hosted product whose purpose is letting users build their own grids or dashboards,
needs the OEM License. Using the sorting, filtering and other grid features your developers enabled
does not. See
[LICENSE.md](https://github.com/apexcharts/Blazor-ApexGrid/blob/main/src/Blazor-ApexGrid-Enterprise/LICENSE.md)
for the full terms, and contact [sales@apexcharts.com](mailto:sales@apexcharts.com) for a license.

Licensing is offline: the key is checked in the browser with no network calls and nothing is
blocked. Each enterprise grid renders a trial watermark (the `license-watermark` part) until a
valid Premium (or higher) key is set. So it shows with no key, with one that fails its signature
check or whose subscription has ended, and (from apex-grid-enterprise 0.11.1) with a valid Pro or
Community key, whose plan does not include ApexGrid Enterprise. A key that is set but cannot be
used logs a console error that says why, and a valid key on a lower plan logs one console
warning that its plan does not include a product on the page (the key itself is never logged).
One key covers every Apex product your plan includes. Community `ApexGrid` components on the
same page never show the watermark. The key is page-wide: the key set here also covers them (it
silences the keyless console line apex-grid logs on production hosts), and one set with
Blazor-ApexGrid's `AddApexGrid` or `ApexGrid.SetLicense` covers the enterprise grids.

Built on [apex-grid-enterprise](https://www.npmjs.com/package/apex-grid-enterprise) v0.12.0 and
the apex-grid v5.4.0 core from Blazor-ApexGrid 1.4.0.
