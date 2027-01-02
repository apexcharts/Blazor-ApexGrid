# Blazor-ApexGrid

A Blazor wrapper for [apex-grid](https://www.npmjs.com/package/apex-grid), a Lit-based
web-component data grid. The core library (and its dependencies) are bundled into a single
self-contained ES module and shipped inside this package, so no `<script>` tag, CDN reference,
or npm build step is required in your app.

- **Typed** `ApexGrid<TItem>` component with strongly-typed columns and events.
- **Data pipeline**: sorting, filtering, quick filter, and (local or remote) pagination.
- **Toolbar and header**: a built-in search box and CSV export menu with your file name, and
  a header you can hide for compact tiles.
- **Selection**: single or multiple, with an optional checkbox column.
- **Inline editing**: cell or row mode, with undo/redo history.
- **Column operations**: pin, reorder, resize, show/hide.
- **Rows**: pinning to sticky bands and drag/keyboard reordering.
- **Tree data** and **row detail** expansion.
- **Chart columns**: an ApexCharts chart in every cell, drawn with an ApexCharts the app loads.
- **State persistence**: capture and restore a JSON snapshot of the whole view.
- Multi-targets **net8.0**, **net9.0**, and **net10.0**.
- **Enterprise features** (grouping, aggregation, pivot, a total row, range selection, a context
  menu, XLSX export) are in the separate, commercially licensed
  [Blazor-ApexGrid-Enterprise](#enterprise-features) package.

## Installation

```bash
dotnet add package Blazor-ApexGrid
```

No other setup is needed: the grid's JavaScript and styles are served automatically from
`_content/Blazor-ApexGrid/`.

## Quick start

```razor
@using Blazor_ApexGrid.Components
@using Blazor_ApexGrid.Models

<ApexGrid TItem="Person"
          Data="people"
          Columns="columns"
          Height="360px"
          Pagination="pagination"
          Selection="selection"
          OnRowSelected="OnRowSelected" />

@code {
    private readonly PaginationConfiguration pagination = new() { Enabled = true, PageSize = 10 };
    private readonly GridSelectionConfiguration selection = new()
    {
        Enabled = true, Mode = SelectionMode.Multiple, ShowCheckboxColumn = true,
    };

    private readonly List<GridColumn<Person>> columns = new()
    {
        new() { Key = "name", HeaderText = "Name", Sort = true, Filter = true },
        new() { Key = "age", HeaderText = "Age", Type = GridDataType.Number, Sort = true },
        new() { Key = "role", HeaderText = "Role", Filter = true },
    };

    private List<Person> people = new()
    {
        new() { Name = "Ada Lovelace", Age = 36, Role = "Mathematician" },
        new() { Name = "Alan Turing", Age = 41, Role = "Computer Scientist" },
    };

    private void OnRowSelected(GridRowSelectedEventArgs<Person> e) { /* e.Selected, e.Added, e.Removed */ }

    public class Person
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Role { get; set; } = "";
    }
}
```

> Column `Key` values bind to your row properties by their serialized (camelCase) name, so a
> `Name` property is referenced as `"name"`.

### Good to know

- **Editing a row in place needs `RefreshAsync()`.** The grid redraws when `Data` is reassigned
  or its row count changes. Changing a property on a row already in the list does neither, so
  call `await grid.RefreshAsync()` to show the edit.
- **Set `RowIdKey` when rows have an id.** Every change to `Data`, and every `RefreshAsync()`,
  reaches the grid as new objects, so the grid cannot tell a reloaded row from a new one.
  `RowIdKey="id"` (the camelCase field name) keeps row pins, a manual row order, the selection
  and the expanded rows across data changes, and makes `GetStateAsync` capture selected and
  expanded rows by id instead of by position.
- **The selection and the expanded rows follow the data.** From 1.4.0 (apex-grid 5.4.0) each
  push of `Data` carries them onto the new records. With `RowIdKey`, a selected or expanded row
  whose id is still in the list stays selected and open (detail panels and tree parents alike),
  so a `RefreshAsync()` or a reload that returns new objects for the same records keeps what the
  user picked. A row that is gone, such as one your code removed from `Data`, is deselected and
  closed and reported once: `OnRowSelected` lists it in `Removed`, with an empty `Added` and the
  rows still selected in `Selected`, and for a detail panel `OnRowExpanded` lists it in
  `Removed`, with the rows still open in `Expanded`. No `OnRowSelecting` or `OnRowExpanding`
  comes first, since there is nothing to cancel. Without `RowIdKey` every pushed row is a new
  record, so each `Data` change or `RefreshAsync()` clears the whole selection, closes every
  detail panel and reports all of them that way. `SetStateAsync` looks up saved selected and
  expanded rows in the rows the grid holds when it is called, and drops the ones it cannot find.
  Call it once the grid has the rows, that is after the render that pushes the new `Data`, not
  in the same handler that assigns `Data`.
- **Body rows are recycled.** From 1.2.0 (apex-grid 4.0) a scroll, sort or filter re-binds the
  rendered row elements, and their cells, to the records now in view instead of building new ones,
  so a row element can show another record later. Set `RowRecycling="false"` (rendered as
  `row-recycling="false"`) to keep each row element with its record, for example when a cell
  template keeps state in the elements it creates, or when JavaScript interop holds row elements
  across a scroll or a sort.
- **A data change clears undo history.** For the same reason, the grid treats every push of
  `Data` (including `RefreshAsync()`) as new records and drops its undo and redo stacks, since
  those edits were made to rows it no longer holds.
- **Give the grid a bounded height.** `Height` defaults to `400px`. A percentage only works if
  the parent has a height of its own; otherwise it resolves to zero and the grid renders as
  nothing.
- **Rows cannot be made unselectable.** The core's `selection.isRowSelectable` is a JavaScript
  predicate, which cannot cross the interop, so it is not modelled: every row is selectable.
- **Most grid-wide settings are read once.** `SortConfiguration`, `Selection`, `Editing`,
  `RowPinning`, `RowReordering`, `ColumnReordering`, `RowIdKey`, `Tree` and `Expansion` apply
  when the grid first renders; to change one later, re-create the component (for example by
  changing its `@key`). `Pagination`, `Data`, the attribute switches (`ShowHeader`,
  `ShowQuickFilter`, `ShowExport`, `ExportFilename`, `RowRecycling`, `DesignSystem`, `Tokens`)
  and `RefreshAsync()` for `Columns` apply on change.
- **Cell, header and editor templates are not supported.** The core takes them as JavaScript
  functions, and nothing crosses the interop as a function: a string sent through
  `AdditionalConfig` stays a string, which the grid cannot call. Use the built-in column types
  (`Type`) and, for a detail panel, `Expansion.DetailTemplateHtml`.

## Columns

`GridColumn<TItem>` mirrors the core column configuration:

| Property | Purpose |
| --- | --- |
| `Key` | Row field to bind (camelCase property name). |
| `HeaderText` | Header label (falls back to `Key`). |
| `Type` | `GridDataType` controlling the cell renderer/editor (Number, String, Boolean, Select, Rating, Date, Image, Currency, Avatar, Badge, Progress, Sparkline, Status, Chart). |
| `Width`, `Hidden`, `Exportable` | Layout and export. |
| `Pinned`, `Reorderable`, `Resizable` | Column operations. |
| `Sort`, `Filter` | Enable sorting/filtering on the column. |
| `Editable` | Allow inline editing (requires grid `Editing`). |
| `Chart` | Chart type, size and ApexCharts options for a `Chart` column (see [Chart columns](#chart-columns)). |
| `AdditionalConfig` | Escape hatch (`[JsonExtensionData]`) for JSON options not modeled above. Function-typed options (templates, formatters) cannot be sent. |

A `Progress` column takes apex-grid's `progress` option (apex-grid 5.3 and later, so from 1.4.0)
through `AdditionalConfig`:

```csharp
new GridColumn<Project>
{
    Key = "health",
    Type = GridDataType.Progress,
    AdditionalConfig = new()
    {
        ["progress"] = JsonSerializer.SerializeToElement(new { tiers = new { good = 90, watch = 50 } }),
    },
}
```

`tiers` is `true` (the default tiers: good from 80 percent, watch from 65, risk below),
`{ good, watch }` (your own lower bounds, in percent; a bound left out keeps its default) or
`false` (every bar takes one untiered fill, `--ag-progress-fill`). The `label` function and the
function form of `tiers` cannot cross the interop.

## Features

### Sorting, filtering, pagination

```razor
<ApexGrid TItem="Person" @ref="grid"
          Data="people" Columns="columns"
          SortConfiguration="new() { Multiple = true, TriState = true }"
          Pagination="new() { Enabled = true, PageSize = 25 }" />
```

Drive them programmatically: `SortAsync`, `ClearSortAsync`, `FilterAsync`, `ClearFilterAsync`,
`SetQuickFilterAsync`, `GotoPageAsync`, `NextPageAsync`/`PreviousPageAsync`,
`FirstPageAsync`/`LastPageAsync`, `SetPageSizeAsync`.

`SortAsync` adds to the current sort: each column it names takes the new direction (`None`
clears it), other sorted columns stay sorted, and a column not sorted yet comes after them, so
it orders only their ties. To replace the sort, call `ClearSortAsync()` first (the rows then
animate twice), or pass the whole sort to `SetStateAsync`, which replaces it and applies
without motion:

```csharp
await grid.SetStateAsync(new
{
    sort = new[] { new GridSortExpression { Key = "name", Direction = SortingDirection.Descending } },
});
```

From 1.4.0 (apex-grid 5.2 and later) `SortAsync` and `ClearSortAsync` animate the rows to their
new order, as a header click does (not when the user prefers reduced motion). Neither raises
`OnSorting` or `OnSorted`.

`Paginator = PaginatorLayout.Compact` on `PaginationConfiguration` always draws the narrow
paginator (summary, previous, "page / count", next). The default, `Full`, adds the page size
select and first and last, and drops them on its own when the grid is too narrow.

A change to `Pagination` after the first render (a new object, or a property set on the same
one before the component re-renders) reaches the grid. The page and page size the user picked
are kept unless the change sets `Page` or `PageSize` to a new value, and `Pagination = null`
turns pagination off.

### Toolbar and header

```razor
<ApexGrid TItem="Person" Data="people" Columns="columns"
          ShowQuickFilter="true" ShowExport="true" ExportFilename="people"
          ShowHeader="showHeader" />
```

- `ShowQuickFilter="true"` renders the built-in search box in the toolbar.
- `ShowExport="true"` renders the export menu, and `ExportFilename` names its download
  (`people.csv`; the default is `data.csv`).
- `ShowHeader="false"` leaves out the column header rows, for a compact table such as a
  dashboard tile. Sort, filter, column widths and the page are kept, and screen readers still
  announce the column names; resizing, the column menu, drag reorder and the filter panel come
  back with the header.

All four are rendered as attributes on the element, so changing them after the first render
takes effect.

The grid's own search box and pager text come from its built-in English strings. This package
does not model the grid's `localeText`.

### Inline editing with undo/redo

```razor
<ApexGrid TItem="Person" @ref="grid" Data="people" Columns="columns"
          Editing="editing" OnCellValueChanged="OnEdited" OnHistoryChanged="OnHistory" />

@code {
    private readonly GridEditingConfiguration editing = new()
    {
        Enabled = true, Mode = EditMode.Cell, Trigger = EditTrigger.DoubleClick,
        History = new() { Enabled = true },
    };
}
```

API: `EditCellAsync`, `EditRowAsync`, `CommitEditAsync`, `CancelEditAsync`, `UndoAsync`,
`RedoAsync`, `ClearHistoryAsync`, `CanUndoAsync`, `CanRedoAsync`. Mark editable columns with
`Editable = true`.

`ApplyEditsAsync` writes a batch of cells by data index. Each write runs the column's
validators and raises `OnCellValueChanging` / `OnCellValueChanged`, and the whole batch is one
undo step and one re-render. It returns a `GridApplyEditsResult` that counts `Applied`,
`Unchanged`, `Invalid`, `Cancelled` and `Skipped` separately.

```csharp
var edits = people.Select((p, i) => new GridCellEdit { DataIndex = i, Column = "age", Value = p.Age + 1 });
var result = await grid.ApplyEditsAsync(edits);   // reaches rows on other pages too
```

### Column and row operations

`PinColumnAsync` / `UnpinColumnAsync` / `MoveColumnAsync` / `UpdateColumnsAsync`; set
`ColumnReordering="true"` for drag reordering. Rows: `PinRowAsync` / `UnpinRowAsync` /
`GetPinnedRowsAsync` (with `RowPinning`), and `MoveRowAsync` (with `RowReordering`).

### Keyboard and touch

- Alt+ArrowDown and Alt+ArrowUp expand and collapse the active row (a row with a detail panel,
  or a tree parent). The plain arrows keep moving between cells, and Space selects the row.
- The checkbox and chevron columns are not tab stops: one Tab from the active cell leaves the
  grid (a control in an open detail panel comes first), and Shift+Tab comes back to the cell.
- The arrow keys reach pinned rows (top band, body, bottom band) and an open detail panel, which
  is a stop of its own; Enter or F2 on the panel moves into its first control.
- On a touch screen, press and hold for about a third of a second before a finger drags a
  reorderable header (`ColumnReordering`) or a row in whole-row mode (`RowReordering` with
  `Handle = false`). A quick swipe still scrolls, and column resize handles drag at once.

### Tree data

The hierarchy is derived from a path array on each row; point `PathKey` at that field. No
callbacks required.

```razor
<ApexGrid TItem="Employee" Data="employees" Columns="columns"
          Tree="new() { Enabled = true, PathKey = &quot;path&quot;, DefaultExpanded = true }" />
```

### Row detail

Expanding a row opens a detail panel beneath it, rendered from an HTML template whose
`{field}` tokens are replaced with the row's (HTML-escaped) values. The panel holds HTML, not a
nested grid.

```razor
<ApexGrid TItem="Product" Data="products" Columns="columns" Expansion="expansion" />

@code {
    private readonly GridExpansionConfiguration expansion = new()
    {
        Enabled = true,
        DetailTemplateHtml = "<div style='padding:12px'><strong>{name}</strong> &mdash; {category}</div>",
    };
}
```

To style elements inside the template from your own CSS, give them a `part` attribute and
list those names in `ExportParts`; then `apex-grid::part(name)` reaches them. The panel itself
is always `apex-grid::part(detail-panel)`.

Expansion/tree API: `ExpandRowAsync`, `CollapseRowAsync`, `ToggleRowExpansionAsync`,
`ExpandAllRowsAsync`, `CollapseAllRowsAsync`, and the `...TreeRow...` equivalents.

### Chart columns

`Type = GridDataType.Chart` draws an ApexCharts chart in every cell of the column. **ApexCharts
is not bundled in this package**, so the column works only when the app loads ApexCharts 8.4.1
or later itself, as a global `window.ApexCharts` from a script tag in `index.html` (WebAssembly)
or `App.razor` (Web App):

```html
<script src="https://cdn.jsdelivr.net/npm/apexcharts@8.8.1/dist/apexcharts.min.js"></script>
```

```csharp
new GridColumn<Stock>
{
    Key = "history", HeaderText = "Last 30 days", Type = GridDataType.Chart,
    Chart = new() { Type = "area", Height = 32, Options = new { stroke = new { width = 1.5 } } },
}
```

A `double[]` value (with `null` entries as gaps, from a `double?[]`) is one series; a pie,
donut, radialBar or polarArea chart takes one value per slice or ring. `Options` merges over
the column defaults and is the same for every row: the core's per-row options function and its
accessible `label` function are JavaScript callbacks and cannot cross the interop.

Without a global ApexCharts the cells stay empty, and the grid logs a console error naming the
chart columns and this fix. Another package's copy of ApexCharts counts only if it sets the
global and is 8.4.1 or later.

**Keep the script tag when the app also uses Blazor-ApexCharts.** Blazor-ApexCharts (8.0 bundles
ApexCharts 8.8.1; 7.x bundles an ApexCharts older than 8.4.1) sets `window.ApexCharts` only when
its own script module loads, which happens when the first `ApexChart` component renders. In a
Blazor app that is after the page's load event, so a grid with a chart column that renders
before any `ApexChart` finds no global, logs the error and keeps its chart cells empty.

### State persistence

```csharp
var snapshot = await grid.GetStateAsync();   // JSON-safe; persist it anywhere
await grid.SetStateAsync(snapshot);          // restore later (only present slices are applied)
```

`GetSchemaAsync` returns a machine-readable description of the grid (columns, available
operations, current state), useful for driving a view editor or an AI layer.

## Ignite UI theming

From Blazor-ApexGrid 1.2.0, which bundles apex-grid 4.0, grids can follow the Ignite UI theme
the page loads: the brand, text and muted text, gridlines, the header, the state colours, the
font, light or dark. It is an add-on and needs no extra license key. Turn it on
once in `Program.cs`:

```csharp
using Blazor_ApexGrid;

ApexGridIgniteUI.Enable();
```

The component then loads `_content/Blazor-ApexGrid/js/apex-grid.ignite-ui.bundle.js` before the
first grid initializes. To load it yourself instead, import it as a module in `index.html` (or
`App.razor`):

```html
<script type="module" src="_content/Blazor-ApexGrid/js/apex-grid.ignite-ui.bundle.js"></script>
```

The Ignite UI tokens (`--ig-*`) rank below everything you set:

| Rank | Source |
| ---- | ------ |
| 1 | An `--ag-*` token you set |
| 2 | An `--apx-*` family token |
| 3 | The Ignite UI theme (`--ig-*`), with the add-on loaded |
| 4 | The built-in values |

A grid follows the Ignite UI light or dark variant, and a theme swap, live: no refresh call is
needed. Per grid:

```razor
<ApexGrid TItem="Product" Data="products" Columns="columns" DesignSystem="false" />
<ApexGrid TItem="Product" Data="products" Columns="columns" Tokens="false" />
```

`DesignSystem="false"` (rendered as `design-system="off"`) turns the Ignite UI colours and font off;
the variant still picks the mode. `Tokens="false"` (rendered as `tokens="off"`) turns off the family
`--apx-*` tokens and Ignite UI, the variant included, for the grid and the content it renders.

The font comes from `--ig-font-family`, which is usually a web font, and the Ignite UI theme sheets
do not load it. Load the font on the page; the grid lays out in CSS, so it picks the font up when it
arrives.

> **Upgrading from apex-grid 3.x.** Before 4.0 the grid read some `--ig-*` tokens on its own. From
> 4.0 it reads none without the add-on, so an app that relied on an Ignite UI stylesheet theming
> the grid calls `ApexGridIgniteUI.Enable()`.

## Events

All events surface as strongly-typed `EventCallback`s. Payloads use string fields for
enum-like values (Blazor's default JSInterop deserialization applies no string-enum converter)
and expose selected/affected rows as your `TItem`.

| Area | Events |
| --- | --- |
| Sorting | `OnSorting`, `OnSorted` |
| Filtering | `OnFiltering`, `OnFiltered`, `OnQuickFilterChanging`, `OnQuickFilterChanged` |
| Pagination | `OnPageChanging`, `OnPageChanged` |
| Selection | `OnRowSelecting`, `OnRowSelected` |
| Columns | `OnColumnPinning`, `OnColumnPinned`, `OnColumnMoving`, `OnColumnMoved` |
| Editing | `OnCellValueChanging`, `OnCellValueChanged`, `OnCellValidationFailed`, `OnHistoryChanged`, `OnRowEditStarted`, `OnRowEditEnded` |
| Rows | `OnRowPinning`, `OnRowPinned`, `OnRowMoving`, `OnRowMoved` |
| Expansion / tree | `OnRowExpanding`, `OnRowExpanded`, `OnTreeRowExpanding`, `OnTreeRowExpanded` |
| State | `OnStateChanged` |

## Enterprise features

Row grouping, aggregations, pivoting, a grand-total row, cell range selection, a context menu
and XLSX export come from apex-grid-enterprise, in a second package:

```bash
dotnet add package Blazor-ApexGrid-Enterprise
```

Its `ApexGridEnterprise<TItem>` component extends `ApexGrid<TItem>`, so everything above works
on it unchanged. It depends on this package and reuses its apex-grid core, so community and
enterprise grids can share a page with one copy of the core. ApexGrid Enterprise is a commercial
product (Premium plan and above; until a Premium or higher key is set it renders a trial
watermark). See
[the Blazor-ApexGrid-Enterprise README](https://github.com/apexcharts/Blazor-ApexGrid/blob/main/src/Blazor-ApexGrid-Enterprise/README.md).

## Live demo

A running sample (data grid, tree and row detail, chart columns, and the enterprise grids) is
deployed at
<https://apexcharts.github.io/Blazor-ApexGrid/>. Source is under
[`src/Blazor-ApexGrid.Sample`](https://github.com/apexcharts/Blazor-ApexGrid/tree/main/src/Blazor-ApexGrid.Sample).

## License key

The grid needs no license key, and nothing on the page changes without one. To set one (the same
ApexCharts key every Apex product on the page reads), do it once in `Program.cs`, before the first
grid renders:

```csharp
builder.Services.AddApexGrid(options =>
{
    options.LicenseKey = builder.Configuration["ApexGrid:LicenseKey"];
});
// or: ApexGrid.SetLicense(key);   (using Blazor_ApexGrid;)
```

Without a key, a grid on a production host (never localhost) logs one console line pointing at
the Community key, free for individuals and small organizations:
<https://apexcharts.com/community-key/>. It also says that from the next major version of
apex-grid a keyless production page shows a small ApexCharts badge, which any license key, a
free Community key included, removes. Any license key silences the line. The key is page-wide,
so Blazor-ApexGrid-Enterprise grids read the same one (and a key set with
`AddApexGridEnterprise` covers the community grids too).

## License

This wrapper bundles [apex-grid](https://www.npmjs.com/package/apex-grid), which is offered
under the ApexCharts dual-license model: a Community License at no cost for individuals and
for organizations, non-profits and educators included, under $1M USD in annual revenue,
operating budget, funding or equivalent financial resources (from February 1, 2027, for every
version; $2M USD until January 31, 2027), and a paid Commercial or OEM license at or above
that. Shipping the grid inside a product you distribute to customers, or a hosted product whose
purpose is letting users build their own grids or dashboards, needs the OEM License whatever
your size. Using the sorting, filtering and other grid features your developers enabled does
not. See [LICENSE.md](https://github.com/apexcharts/Blazor-ApexGrid/blob/main/LICENSE.md) for the full terms.

Built on top of [apex-grid](https://www.npmjs.com/package/apex-grid) v5.4.0.
