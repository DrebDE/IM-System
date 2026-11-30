using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;

namespace ConsignmentStore.WinForms.UI;

/// <summary>
/// Shared helper that sets up read-only DataGridView tables, formats currency/percentage columns,
/// and applies simple green/red status text colors.
/// </summary>
internal static class GridHelper
{
    /// <summary>Configures a DataGridView as read-only, full-row-select, with classic WinForms grid lines.</summary>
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
        grid.BackgroundColor = SystemColors.AppWorkspace;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.GridColor = SystemColors.ControlDark;
        grid.StandardTab = true;

        grid.DataBindingComplete -= OnDataBindingComplete;
        grid.DataBindingComplete += OnDataBindingComplete;
    }

    /// <summary>Displays a list of model rows in the grid while trying to keep the same row selected.</summary>
    public static void Bind<T>(DataGridView grid, IEnumerable<T> rows, Func<T, long>? getKey = null) where T : class
    {
        long? previousKey = null;
        if (getKey != null)
        {
            T? current = Selected<T>(grid);
            if (current != null)
            {
                previousKey = getKey(current);
            }
        }

        BindingList<T> list = new BindingList<T>(rows.ToList());
        grid.DataSource = list;
        ApplyColumnFormats(grid);
        ApplyStatusRowColors(grid);

        if (previousKey.HasValue && getKey != null)
        {
            Select<T>(grid, row => getKey(row) == previousKey.Value);
        }
    }

    public static T? Selected<T>(DataGridView grid) where T : class
    {
        if (grid.CurrentRow == null)
        {
            return null;
        }

        return grid.CurrentRow.DataBoundItem as T;
    }

    public static bool Select<T>(DataGridView grid, Func<T, bool> predicate) where T : class
    {
        foreach (DataGridViewRow row in grid.Rows)
        {
            T? item = row.DataBoundItem as T;
            if (item != null && predicate(item))
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Visible)
                    {
                        grid.CurrentCell = cell;
                        break;
                    }
                }

                row.Selected = true;
                return true;
            }
        }

        return false;
    }

    public static int RowCount(DataGridView grid)
    {
        return grid.Rows.Count;
    }

    private static void OnDataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (sender is DataGridView grid)
        {
            ApplyColumnFormats(grid);
            ApplyStatusRowColors(grid);
        }
    }

    /// <summary>Applies currency ($), percentage (%), and date formats defined on the model properties.</summary>
    private static void ApplyColumnFormats(DataGridView grid)
    {
        Type? itemType = ListBindingHelper.GetListItemType(grid.DataSource);
        if (itemType == null)
        {
            return;
        }

        PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(itemType);
        foreach (DataGridViewColumn column in grid.Columns)
        {
            column.SortMode = DataGridViewColumnSortMode.NotSortable;

            PropertyDescriptor? property = properties[column.DataPropertyName];
            if (property == null)
            {
                continue;
            }

            DisplayFormatAttribute? formatAttr = null;
            foreach (Attribute attr in property.Attributes)
            {
                if (attr is DisplayFormatAttribute found)
                {
                    formatAttr = found;
                    break;
                }
            }

            if (formatAttr == null || string.IsNullOrEmpty(formatAttr.DataFormatString))
            {
                continue;
            }

            column.DefaultCellStyle.Format = formatAttr.DataFormatString;
            column.DefaultCellStyle.FormatProvider = Money.UsCulture;

            if (formatAttr.DataFormatString == DisplayFormats.Currency
                || formatAttr.DataFormatString == DisplayFormats.Percent)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
    }

    /// <summary>Tints row text green for Paid/Active/Available and dark red for Unpaid/Inactive/Withdrawn.</summary>
    private static void ApplyStatusRowColors(DataGridView grid)
    {
        foreach (DataGridViewRow row in grid.Rows)
        {
            Color textColor = SystemColors.ControlText;

            if (row.DataBoundItem is SaleRecord sale)
            {
                if (sale.PayoutId.HasValue)
                {
                    textColor = Color.DarkGreen;
                }
                else if (sale.SellerShareCents > 0)
                {
                    textColor = Color.DarkRed;
                }
            }
            else if (row.DataBoundItem is Item item)
            {
                if (item.Status == ItemStatus.Available)
                {
                    textColor = Color.DarkGreen;
                }
                else if (item.Status == ItemStatus.Withdrawn)
                {
                    textColor = Color.DarkRed;
                }
            }
            else if (row.DataBoundItem is Seller seller)
            {
                textColor = seller.IsActive ? Color.DarkGreen : Color.DarkRed;
            }
            else if (row.DataBoundItem is SellerBalance balance)
            {
                textColor = balance.IsActive ? Color.DarkRed : Color.Maroon;
            }
            else if (row.DataBoundItem is PayoutRecord)
            {
                textColor = Color.DarkGreen;
            }

            row.DefaultCellStyle.ForeColor = textColor;
        }
    }
}
