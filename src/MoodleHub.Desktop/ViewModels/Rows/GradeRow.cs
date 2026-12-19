using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.Input;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>The grade of one course.</summary>
    public record GradeRow(
        string Name,
        string Color,
        string Monogram,
        string Grade,
        [property: JsonIgnore] IRelayCommand OpenCommand);
}
