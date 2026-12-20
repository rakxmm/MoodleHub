using MoodleHub.Core.Errors;
using MoodleHub.Core.Http;
using MoodleHub.Core.Models;

namespace MoodleHub.Core.Hub
{
    /// <summary>Submits files to one assignment.</summary>
    public class SubmissionSender
    {
        private readonly MoodleClient _client;

        public SubmissionSender(MoodleClient client)
        {
            _client = client;
        }

        public async Task SendAsync(
            long courseId, long assignmentId, IReadOnlyList<SubmissionFile> files, bool acceptStatement, CancellationToken ct)
        {
            // Asked again, the teacher may have closed the assignment since it was shown
            var assignment = await _client.GetAssignmentAsync(courseId, assignmentId, ct);

            var rules = await GetRulesAsync(assignment, ct);
            rules.Check(files);
            if (rules.NeedsStatement && !acceptStatement)
                throw new SubmissionRejectedException(SubmissionRejection.StatementNotAccepted, assignment.SubmissionStatement ?? "");

            var uploaded = await UploadAsync(files, ct);
            await SaveAsync(assignment, rules, uploaded[0].ItemId, ct);

            // Before the final step, because a wrong submission could not be taken back
            await CheckSavedAsync(assignment, uploaded, ct);

            if (rules.IsFinal)
                await _client.SubmitForGradingAsync(assignment.Id, acceptStatement, ct);
        }

        private async Task<SubmissionRules> GetRulesAsync(Assignment assignment, CancellationToken ct)
            => new SubmissionRules(assignment, await _client.GetSubmissionStatusAsync(assignment.Id, ct));

        private async Task<IReadOnlyList<UploadedFile>> UploadAsync(IReadOnlyList<SubmissionFile> files, CancellationToken ct)
        {
            var uploaded = new List<UploadedFile>();
            foreach (var file in files)
            {
                // All files have to be in the area that Moodle created for the first one
                var draftId = uploaded.FirstOrDefault()?.ItemId ?? 0;

                await using var content = file.Open();
                uploaded.Add(await _client.UploadAsync(file.Name, content, draftId, ct));
            }
            return uploaded;
        }

        private async Task SaveAsync(Assignment assignment, SubmissionRules rules, long draftId, CancellationToken ct)
        {
            var content = new Dictionary<string, object?> { ["files_filemanager"] = draftId };

            // Moodle expects a text whenever the assignment accepts one
            if (rules.AcceptsText)
                content["onlinetext_editor"] = new Dictionary<string, object?> { ["text"] = "", ["format"] = 1, ["itemid"] = 0 };

            await _client.SaveSubmissionAsync(assignment.Id, content, ct);
        }

        private async Task CheckSavedAsync(Assignment assignment, IReadOnlyList<UploadedFile> uploaded, CancellationToken ct)
        {
            var rules = await GetRulesAsync(assignment, ct);
            var missing = uploaded.Select(x => x.FileName).Except(rules.CurrentFiles.Select(x => x.FileName)).ToList();
            if (missing.Count > 0)
                throw new SubmissionRejectedException(SubmissionRejection.FilesMissing, string.Join(", ", missing));
        }
    }
}
