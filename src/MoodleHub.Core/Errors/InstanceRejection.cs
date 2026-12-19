namespace MoodleHub.Core.Errors
{
    /// <summary>Why an instance cannot be added or removed.</summary>
    public enum InstanceRejection
    {
        InvalidAddress,

        AlreadyAdded,

        NotMoodle,

        // Moodle reports another address as its own
        DifferentAddress,

        // Login goes through the browser (SSO), not supported yet
        BrowserLogin,

        // The administrator has not enabled web services for the mobile app
        ServicesDisabled,

        // It comes from the configuration file and can only be removed there
        Configured,
    }
}
