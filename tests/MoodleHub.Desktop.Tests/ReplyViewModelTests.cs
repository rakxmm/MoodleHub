using MoodleHub.Desktop.ViewModels;

namespace MoodleHub.Desktop.Tests
{
    public class ReplyViewModelTests
    {
        private readonly List<string> _sent = [];
        private int _reloads;
        private bool _fails;

        private ReplyViewModel Create()
            => new ReplyViewModel(
                message =>
                {
                    _sent.Add(message);
                    return _fails ? Task.FromException(new InvalidOperationException("no")) : Task.CompletedTask;
                },
                () =>
                {
                    _reloads++;
                    return Task.CompletedTask;
                });

        [Fact]
        public async Task Reply_is_sent_only_by_the_button()
        {
            var reply = Create();
            reply.OpenCommand.Execute(null);
            Assert.False(reply.SendCommand.CanExecute(null));

            reply.Message = "Thanks";
            Assert.Empty(_sent);

            await reply.SendCommand.ExecuteAsync(null);

            Assert.Equal(["Thanks"], _sent);
            Assert.Equal((false, "", 1), (reply.IsOpen, reply.Message, _reloads));
        }

        [Fact]
        public async Task Failed_reply_keeps_the_text()
        {
            _fails = true;
            var reply = Create();
            reply.OpenCommand.Execute(null);
            reply.Message = "Thanks";

            await reply.SendCommand.ExecuteAsync(null);

            Assert.Equal((true, "Thanks", 0), (reply.IsOpen, reply.Message, _reloads));
            Assert.NotNull(reply.Error);
        }
    }
}
