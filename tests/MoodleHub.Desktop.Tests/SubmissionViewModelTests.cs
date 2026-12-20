using System.IO;
using MoodleHub.Core.Hub;
using MoodleHub.Core.Models;
using MoodleHub.Desktop.ViewModels;

namespace MoodleHub.Desktop.Tests
{
    public class SubmissionViewModelTests : IDisposable
    {
        private readonly string _file = Path.GetTempFileName();
        private readonly List<IReadOnlyList<SubmissionFile>> _submitted = [];
        private int _reloads;
        private Exception? _failure;

        public void Dispose() => File.Delete(_file);

        private SubmissionViewModel Create(string maxFiles = "1")
        {
            var assignment = new Assignment
            {
                Configs =
                [
                    new() { Plugin = "file", SubType = "assignsubmission", Name = "enabled", Value = "1" },
                    new() { Plugin = "file", SubType = "assignsubmission", Name = "maxfilesubmissions", Value = maxFiles },
                ],
            };
            var status = new SubmissionStatus { LastAttempt = new SubmissionAttempt { CanEdit = true } };
            return new SubmissionViewModel(new SubmissionRules(assignment, status), "", SubmitAsync, () =>
            {
                _reloads++;
                return Task.CompletedTask;
            });
        }

        private Task SubmitAsync(IReadOnlyList<SubmissionFile> files)
        {
            _submitted.Add(files);
            return _failure == null ? Task.CompletedTask : Task.FromException(_failure);
        }

        [Fact]
        public async Task Choosing_files_sends_nothing_before_the_confirmation()
        {
            var submission = Create();

            await submission.SelectAsync([_file]);

            Assert.True(submission.IsOpen);
            Assert.Contains(Path.GetFileName(_file), submission.FileList);
            Assert.Empty(_submitted);

            submission.CancelCommand.Execute(null);

            Assert.False(submission.IsOpen);
            Assert.Empty(_submitted);
        }

        [Fact]
        public async Task Confirmed_files_are_sent_once_and_the_page_is_reloaded()
        {
            var submission = Create();
            await submission.SelectAsync([_file]);

            await submission.SubmitCommand.ExecuteAsync(null);

            Assert.Equal(Path.GetFileName(_file), Assert.Single(Assert.Single(_submitted)).Name);
            Assert.False(submission.IsOpen);
            Assert.Equal(1, _reloads);
        }

        [Fact]
        public async Task Failed_submission_keeps_the_files_and_says_why()
        {
            _failure = new IOException("disk");
            var submission = Create();
            await submission.SelectAsync([_file]);

            await submission.SubmitCommand.ExecuteAsync(null);

            Assert.True(submission.IsOpen);
            Assert.Contains("disk", submission.Error);
            Assert.Equal(0, _reloads);
        }

        [Fact]
        public async Task Files_over_the_limit_cannot_be_confirmed()
        {
            var submission = Create(maxFiles: "1");

            await submission.SelectAsync([_file, _file]);

            Assert.False(submission.IsOpen);
            Assert.Contains("1", submission.Error);
        }
    }
}
