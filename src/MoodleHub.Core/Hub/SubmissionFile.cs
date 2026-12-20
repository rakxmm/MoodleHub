namespace MoodleHub.Core.Hub
{
    /// <summary>A file the user wants to submit.</summary>
    public record SubmissionFile(string Name, long Size, Func<Stream> Open)
    {
        public static SubmissionFile FromPath(string path)
            => new SubmissionFile(Path.GetFileName(path), new FileInfo(path).Length, () => OpenShared(path));

        // The file may still be open in Word
        private static FileStream OpenShared(string path)
            => new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
    }
}
