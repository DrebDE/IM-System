namespace ConsignmentStore.WinForms.UI;

/// <summary>Represents one item inside a filter ComboBox (such as "All Sellers").</summary>
internal sealed class FilterOption<T>
{
    public FilterOption(string label, T value)
    {
        Label = label;
        Value = value;
    }

    public string Label { get; }
    public T Value { get; }

    public override string ToString()
    {
        return Label;
    }
}
