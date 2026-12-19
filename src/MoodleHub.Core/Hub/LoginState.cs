namespace MoodleHub.Core.Hub
{
    public enum LoginState
    {
        LoggedOut,

        LoggedIn,

        TokenInvalid,

        // A token is stored, but the instance could not confirm it
        Unavailable,
    }
}
