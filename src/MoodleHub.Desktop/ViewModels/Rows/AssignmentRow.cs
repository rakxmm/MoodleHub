using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.Input;

namespace MoodleHub.Desktop.ViewModels
{
    public record AssignmentRow(
        string Name,
        string Detail,
        string Status,
        string Grade,
        bool IsDone,
        bool IsLate,
        [property: JsonIgnore] IRelayCommand OpenCommand);
}
