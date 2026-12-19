using MoodleHub.Core.Models;

namespace MoodleHub.Core.Hub
{
    /// <param name="Removable">Added by the user, not by the configuration file.</param>
    public record InstanceStatus(
        string Name,
        string BaseUrl,
        bool Removable,
        LoginState Login,
        SiteInfo? Site = null,
        string? Error = null);
}
