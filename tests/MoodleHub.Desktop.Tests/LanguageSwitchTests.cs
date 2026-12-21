using System.IO;
using Microsoft.Extensions.DependencyInjection;
using MoodleHub.Core;
using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Tests;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.ViewModels;

namespace MoodleHub.Desktop.Tests
{
    // The language is shared by the whole app, so no other test may run at the same time
    [CollectionDefinition(nameof(LanguageSwitchTests), DisableParallelization = true)]
    public class LanguageSwitchCollection;

    [Collection(nameof(LanguageSwitchTests))]
    public class LanguageSwitchTests : IDisposable
    {
        private readonly string _data = Directory.CreateTempSubdirectory("moodlehub-").FullName;
        private readonly ShellViewModel _shell;

        public LanguageSwitchTests()
        {
            var services = new ServiceCollection();
            services.AddMoodleHubCore();
            services.AddMoodleHubDesktop(_data, Path.GetTempPath());
            services.Configure<MoodleOptions>(x => x.Instances = [new MoodleInstance { Name = "a", BaseUrl = "https://a.test" }]);
            services.AddSingleton<ITokenStore>(new FakeTokenStore("a"));
            services.AddSingleton<IInstanceStore>(new FakeInstanceStore());
            services.AddSingleton<IHttpClientFactory>(new FakeHandler(_ => FakeHandler.JsonResponse("""{"events":[]}""")));
            _shell = services.BuildServiceProvider().GetRequiredService<ShellViewModel>();
        }

        public void Dispose()
        {
            Translator.Instance.Strings = new SlovakStrings();
            Directory.Delete(_data, recursive: true);
        }

        [Fact]
        public void Language_can_be_switched_again_and_again()
        {
            var settings = Assert.IsType<SettingsViewModel>(_shell.Settings.Page);

            foreach (var (index, title) in new[] { (1, "Settings"), (0, "Nastavenia"), (1, "Settings"), (0, "Nastavenia") })
            {
                // The switch on the screen stays bound to this page
                settings.LanguageIndex = index;

                Assert.Same(settings, _shell.Settings.Page);
                Assert.Equal(index, settings.LanguageIndex);
                Assert.Equal(title, _shell.Settings.Title);
                Assert.Equal(title, settings.Title);
            }
        }
    }
}
