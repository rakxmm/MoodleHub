using System.Globalization;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Models;

namespace MoodleHub.Core.Hub
{
    /// <summary>
    /// What the assignment allows. Moodle checks most of it only in its own web form: through the web service
    /// it would silently leave out the files that do not fit.
    /// </summary>
    public class SubmissionRules
    {
        public const string FilePlugin = "file";
        public const string TextPlugin = "onlinetext";

        private const string CommentPlugin = "comments";

        private readonly Assignment _assignment;
        private readonly SubmissionAttempt? _attempt;

        public SubmissionRules(Assignment assignment, SubmissionStatus? status)
        {
            _assignment = assignment;
            _attempt = status?.LastAttempt;
        }

        /// <summary>False also when a part of the submission would get lost, it can be done in Moodle then.</summary>
        public bool CanSubmitFiles
            => _attempt != null
                && _attempt.CanEdit
                && !_attempt.Locked
                && !_assignment.NoSubmissions
                && IsEnabled(FilePlugin)
                && !HasText
                && !HasUnknownPlugin;

        public bool AcceptsText => IsEnabled(TextPlugin);

        /// <summary>The submission cannot be changed after it was sent.</summary>
        public bool IsFinal => _assignment.SubmissionDrafts;

        public bool IsForGroup => _assignment.TeamSubmission;

        public bool NeedsStatement => _assignment.RequireSubmissionStatement;

        /// <summary>Files submitted before, new files replace them.</summary>
        public IReadOnlyList<MoodleFileInfo> CurrentFiles
            => GetPlugins(FilePlugin).SelectMany(x => x.FileAreas).SelectMany(x => x.Files).ToList();

        /// <summary>Null when Moodle does not say.</summary>
        private long? MaxFiles => GetNumber("maxfilesubmissions");

        // 0 means the limit of the whole Moodle, which is checked during the upload
        private long? MaxFileSize => GetNumber("maxsubmissionsizebytes");

        private bool HasText
            => GetPlugins(TextPlugin).SelectMany(x => x.EditorFields).Any(x => !string.IsNullOrWhiteSpace(x.Text));

        private bool HasUnknownPlugin
            => SubmissionConfigs.Any(x => x.Plugin != FilePlugin && x.Plugin != TextPlugin && x.Plugin != CommentPlugin);

        private IEnumerable<AssignmentConfig> SubmissionConfigs
            => _assignment.Configs.Where(x => x.SubType == "assignsubmission");

        public void Check(IReadOnlyList<SubmissionFile> files)
        {
            if (!CanSubmitFiles)
                throw new SubmissionRejectedException(SubmissionRejection.NotPossible);

            if (files.Count == 0)
                throw new SubmissionRejectedException(SubmissionRejection.NoFiles);

            if (files.Count > MaxFiles)
                throw new SubmissionRejectedException(SubmissionRejection.TooManyFiles, $"{MaxFiles}");

            var tooBig = files.FirstOrDefault(x => MaxFileSize > 0 && x.Size > MaxFileSize);
            if (tooBig != null)
                throw new SubmissionRejectedException(SubmissionRejection.FileTooBig, tooBig.Name);

            var types = GetAllowedTypes();
            if (types.Count > 0 && files.Any(x => !types.Contains(Path.GetExtension(x.Name).ToLowerInvariant())))
                throw new SubmissionRejectedException(SubmissionRejection.WrongFileType, string.Join(", ", types));
        }

        /// <summary>Empty when everything is allowed, or when the teacher used names of groups like "document".</summary>
        private IReadOnlyList<string> GetAllowedTypes()
        {
            var types = (GetValue("filetypeslist") ?? "").ToLowerInvariant()
                .Split([',', ';', ' '], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            return types.All(x => x.StartsWith('.')) ? types : [];
        }

        private IEnumerable<SubmissionPlugin> GetPlugins(string type)
            => _attempt?.Current?.Plugins.Where(x => x.Type == type) ?? [];

        private bool IsEnabled(string plugin)
            => SubmissionConfigs.Any(x => x.Plugin == plugin && x.Name == "enabled" && x.Value == "1");

        private long? GetNumber(string name)
            => long.TryParse(GetValue(name), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : null;

        private string? GetValue(string name)
            => SubmissionConfigs.FirstOrDefault(x => x.Plugin == FilePlugin && x.Name == name)?.Value;
    }
}
