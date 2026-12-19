using System.IO;
using Microsoft.Extensions.DependencyInjection;
using MoodleHub.Core;
using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Tests;
using MoodleHub.Desktop.ViewModels;

namespace MoodleHub.Desktop.Tests
{
    public class DependencyInjectionTests
    {
        [Fact]
        public void Everything_the_window_needs_is_registered()
        {
            var services = new ServiceCollection();
            services.AddMoodleHubCore();
            services.AddMoodleHubDesktop(Path.Combine(Path.GetTempPath(), "moodlehub-missing.json"), Path.GetTempPath());
            services.AddSingleton<ITokenStore>(new FakeTokenStore());
            services.AddSingleton<IInstanceStore>(new FakeInstanceStore());

            using var provider = services.BuildServiceProvider();

            Assert.NotNull(provider.GetRequiredService<ShellViewModel>());
        }
    }
}
