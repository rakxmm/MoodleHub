namespace MoodleHub.Storage
{
    public static class DataDirectory
    {
        /// <param name="configured">Null or empty for the default under the user's local app data.</param>
        public static string Resolve(string? configured)
        {
            if (!string.IsNullOrEmpty(configured))
                return Path.GetFullPath(configured);

            // Without Create the path is empty on a Linux account that does not have the folder yet
            var localAppData = Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create);
            return Path.Combine(localAppData, "MoodleHub");
        }
    }
}
