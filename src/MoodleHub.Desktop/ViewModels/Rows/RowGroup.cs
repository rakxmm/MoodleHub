namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>Rows under one heading.</summary>
    public record RowGroup<TRow>(string Title, IReadOnlyList<TRow> Rows);
}
