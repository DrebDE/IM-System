namespace ConsignmentStore.WinForms.UI;

/// <summary>Represents a labeled option in a filter ComboBox (such as "All Sellers").</summary>
internal sealed class FilterOption<T>(string label, T value)
{
    public string Label { get; } = label;
    public T Value { get; } = value;

    public override string ToString() => Label;
}
