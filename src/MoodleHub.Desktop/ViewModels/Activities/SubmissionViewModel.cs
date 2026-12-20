using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>
    /// Submits files to one assignment. Choosing the files only shows what is going to happen,
    /// nothing is sent before the user confirms it.
    /// </summary>
    public partial class SubmissionViewModel : ActionViewModel
    {
        private readonly SubmissionRules _rules;
        private readonly Func<IReadOnlyList<SubmissionFile>, Task> _submit;
        private readonly Func<Task> _reload;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsOpen), nameof(FileList))]
        private IReadOnlyList<SubmissionFile> _files = [];

        /// <param name="warning">What the user has to know before submitting.</param>
        public SubmissionViewModel(
            SubmissionRules rules, string warning, Func<IReadOnlyList<SubmissionFile>, Task> submit, Func<Task> reload)
        {
            _rules = rules;
            _submit = submit;
            _reload = reload;
            Warning = warning;
        }

        public string ChooseText => _rules.CurrentFiles.Count == 0 ? Strings.Current.SubmitFiles : Strings.Current.ChangeFiles;

        public string Warning { get; }

        public bool IsOpen => Files.Count > 0;

        public string FileList => string.Join('\n', Files.Select(x => Text.Join(x.Name, Text.FileSize(x.Size))));

        public async Task SelectAsync(IReadOnlyList<string> paths)
        {
            Files = [];
            await RunAsync(() =>
            {
                var files = paths.Select(SubmissionFile.FromPath).ToList();
                _rules.Check(files);
                Files = files;
                return Task.CompletedTask;
            });
        }

        [RelayCommand]
        private async Task ChooseAsync()
        {
            var paths = FilePicker.Choose(ChooseText);
            if (paths.Count > 0)
                await SelectAsync(paths);
        }

        [RelayCommand]
        private void Cancel()
        {
            Files = [];
            Error = null;
        }

        [RelayCommand]
        private async Task SubmitAsync()
        {
            await RunAsync(async () =>
            {
                await Task.Run(() => _submit(Files));
                Files = [];
            });

            if (Error == null)
                await _reload();
        }
    }
}
