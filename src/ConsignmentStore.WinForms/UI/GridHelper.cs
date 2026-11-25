using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;

namespace ConsignmentStore.WinForms.UI;

/// <summary>Standard setup for read-only result grids and type-driven column formatting.</summary>
internal static class GridHelper
{
    /// <summary>Makes a grid read-only, full-row-select, and formats columns from the bound type's attributes.</summary>
    public static void ConfigureReadOnly(DataGridView grid)
    {
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AllowUserToOrderColumns = false;
        grid.EditMode = DataGridViewEditMode.EditProgrammatically;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.RowHeadersVisible = false;
        grid.AutoGenerateColumns = true;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        grid.BackgroundColor = SystemColors.Window;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.StandardTab = true;
        grid.DataBindingComplete -= OnDataBindingComplete;
        grid.DataBindingComplete += OnDataBindingComplete;
    }

    /// <summary>Binds rows to the grid, trying to keep the selection on the same key.</summary>
    public static void Bind<T>(DataGridView grid, IEnumerable<T> rows, Func<T, long>? key = null) where T : class
    {
        long? selectedKey = key is not null && Selected<T>(grid) is { } current ? key(current) : null;
        var list = new BindingList<T>(rows.ToList());
        grid.DataSource = list;
        ApplyFormats(grid);

        if (selectedKey is { } wanted && key is not null)
        {
            Select(grid, (T row) => key(row) == wanted);
        }
    }

    public static T? Selected<T>(DataGridView grid) where T : class =>
        grid.CurrentRow?.DataBoundItem as T;

    /// <summary>Selects the first row matching the predicate. Returns false if none matched.</summary>
    public static bool Select<T>(DataGridView grid, Func<T, bool> predicate) where T : class
    {
        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.DataBoundItem is T item && predicate(item))
            {
                DataGridViewCell? firstVisible = row.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
                if (firstVisible is not null)
                {
                    grid.CurrentCell = firstVisible;
                }

                row.Selected = true;
                return true;
            }
        }

        return false;
    }

    public static int RowCount(DataGridView grid) => grid.Rows.Count;

    private static void OnDataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (sender is DataGridView grid)
        {
            ApplyFormats(grid);
        }
    }

    private static void ApplyFormats(DataGridView grid)
    {
        Type? itemType = ListBindingHelper.GetListItemType(grid.DataSource);
        if (itemType is null)
        {
            return;
        }

        PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(itemType);
        foreach (DataGridViewColumn column in grid.Columns)
        {
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            PropertyDescriptor? property = properties[column.DataPropertyName];
            string? format = property?.Attributes.OfType<DisplayFormatAttribute>().FirstOrDefault()?.DataFormatString;
            if (format is null)
            {
                continue;
            }

            column.DefaultCellStyle.Format = format;
            column.DefaultCellStyle.FormatProvider = Money.UsCulture;
            if (format is DisplayFormats.Currency or DisplayFormats.Percent)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
    }
}
