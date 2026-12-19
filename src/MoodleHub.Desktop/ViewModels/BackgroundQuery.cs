namespace MoodleHub.Desktop.ViewModels
{
    public static class BackgroundQuery
    {
        /// <summary>Runs a query off the UI thread and drops the result if it was cancelled meanwhile.</summary>
        public static async Task<T> RunAsync<T>(Func<Task<T>> query, CancellationToken ct)
        {
            var result = await Task.Run(query, ct);
            ct.ThrowIfCancellationRequested();
            return result;
        }
    }
}
