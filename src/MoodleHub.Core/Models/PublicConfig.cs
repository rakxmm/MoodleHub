namespace MoodleHub.Core.Models
{
    public record PublicConfig
    {
        public string? SiteName { get; init; }
        public string? WwwRoot { get; init; }
        public int TypeOfLogin { get; init; }
        public string? LaunchUrl { get; init; }
        public bool EnableWebServices { get; init; }
        public bool EnableMobileWebService { get; init; }
        public bool MaintenanceEnabled { get; init; }
        public string? MaintenanceMessage { get; init; }
        public string? Release { get; init; }
        public string? Version { get; init; }

        public MoodleLoginType LoginType
            => Enum.IsDefined((MoodleLoginType)TypeOfLogin) ? (MoodleLoginType)TypeOfLogin : MoodleLoginType.Unknown;

        /// <summary>True when MoodleHub can log in with username and password (no SSO).</summary>
        public bool PasswordLoginSupported
            => LoginType == MoodleLoginType.InApp && EnableWebServices && EnableMobileWebService;
    }
}
