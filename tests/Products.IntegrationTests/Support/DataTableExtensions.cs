using System.Globalization;
using Reqnroll;

namespace Products.IntegrationTests.Support;

internal static class DataTableExtensions
{
    /// <summary>Marker that can be put in a table cell to send an explicit <c>null</c>.</summary>
    private const string NullMarker = "<null>";

    public static DataTableRow SingleRow(this DataTable table) =>
        table.Rows.Count == 1 ? table.Rows[0] : throw new ArgumentException("Expected a table with exactly one row.");

    public static ProductRequest ToProductRequest(this DataTableRow row) => new(
        row.Text("Name"),
        row.Text("Category"),
        row.Decimal("Price"),
        row.Text("Quantity") is { } quantity ? int.Parse(quantity, CultureInfo.InvariantCulture) : null);

    /// <summary>Returns the cell text; an empty cell, a missing column or "&lt;null&gt;" give <c>null</c>.</summary>
    public static string? Text(this DataTableRow row, string column) =>
        row.TryGetValue(column, out var value) && value != NullMarker && value.Length > 0 ? value : null;

    public static decimal? Decimal(this DataTableRow row, string column) =>
        row.Text(column) is { } value ? decimal.Parse(value, CultureInfo.InvariantCulture) : null;
}
