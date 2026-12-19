using System.Net;
using Microsoft.Extensions.DependencyInjection;
using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Hub;

namespace MoodleHub.Core.Tests
{
    public class AddInstanceTests
    {
        private const string Address = "https://new.test";

        private readonly FakeInstanceStore _store = new();
        private readonly FakeTokenStore _tokens = new("a", "new");

        private AccountService Accounts(FakeHandler handler)
        {
            var services = new ServiceCollection().AddMoodleHubCore();
            services.Configure<MoodleOptions>(o => o.Instances = [new() { Name = "a", BaseUrl = "https://a.test" }]);
            services.AddSingleton<ITokenStore>(_tokens);
            services.AddSingleton<IInstanceStore>(_store);
            services.AddSingleton<IHttpClientFactory>(handler);
            return services.BuildServiceProvider().GetRequiredService<AccountService>();
        }

        private static FakeHandler Config(int typeOfLogin = 1, int mobile = 1, string root = Address) => FakeHandler.Json(
            $$$"""[{"error":false,"data":{"wwwroot":"{{{root}}}","typeoflogin":{{{typeOfLogin}}},"enablewebservices":1,"enablemobilewebservice":{{{mobile}}}}}]""");

        [Fact]
        public async Task Added_instance_is_usable_and_survives_a_restart()
        {
            var instance = await Accounts(Config()).AddInstanceAsync("new.test/login/index.php");

            Assert.Equal(("new", Address), (instance.Name, instance.BaseUrl));
            Assert.Equal(Address, Assert.Single(_store.Instances).BaseUrl);

            var restarted = await Accounts(FakeHandler.Json("""{"userid":1}""")).GetInstancesAsync();
            Assert.Equal([("a", false), ("new", true)], restarted.Select(s => (s.Name, s.Removable)));
        }

        [Theory]
        [InlineData(2, 1, InstanceRejection.BrowserLogin)]
        [InlineData(1, 0, InstanceRejection.ServicesDisabled)]
        public async Task Moodle_that_cannot_work_is_not_added(int typeOfLogin, int mobile, InstanceRejection reason)
        {
            var e = await Assert.ThrowsAsync<InstanceRejectedException>(
                () => Accounts(Config(typeOfLogin, mobile)).AddInstanceAsync(Address));

            Assert.Equal(reason, e.Reason);
            Assert.Empty(_store.Instances);
        }

        [Fact]
        public async Task Moodle_on_another_address_is_not_trusted_silently()
        {
            var e = await Assert.ThrowsAsync<InstanceRejectedException>(
                () => Accounts(Config(root: "https://evil.test")).AddInstanceAsync(Address));

            Assert.Equal((InstanceRejection.DifferentAddress, "https://evil.test"), (e.Reason, e.ActualAddress));
        }

        [Fact]
        public async Task Missing_path_is_taken_from_moodle_itself()
        {
            var instance = await Accounts(Config(root: Address + "/moodle")).AddInstanceAsync(Address);

            Assert.Equal(Address + "/moodle", instance.BaseUrl);
        }

        [Fact]
        public async Task Page_that_is_not_moodle_is_rejected()
        {
            var e = await Assert.ThrowsAsync<InstanceRejectedException>(
                () => Accounts(new FakeHandler(_ => new(HttpStatusCode.NotFound))).AddInstanceAsync(Address));

            Assert.Equal(InstanceRejection.NotMoodle, e.Reason);
        }

        [Theory]
        [InlineData("nonsense", InstanceRejection.InvalidAddress)]
        [InlineData("https://A.test/my/", InstanceRejection.AlreadyAdded)]
        public async Task Bad_input_is_rejected_without_a_request(string address, InstanceRejection reason)
        {
            var handler = Config();

            var e = await Assert.ThrowsAsync<InstanceRejectedException>(() => Accounts(handler).AddInstanceAsync(address));

            Assert.Equal(reason, e.Reason);
            Assert.Empty(handler.Requests);
        }

        [Fact]
        public async Task Removing_forgets_the_token_too_but_configured_instances_stay()
        {
            var accounts = Accounts(Config());
            var added = await accounts.AddInstanceAsync(Address);

            await accounts.RemoveInstanceAsync("new");

            Assert.Empty(_store.Instances);
            Assert.Null(await _tokens.GetAsync(added));
            var e = await Assert.ThrowsAsync<InstanceRejectedException>(() => accounts.RemoveInstanceAsync("a"));
            Assert.Equal(InstanceRejection.Configured, e.Reason);
            Assert.NotNull(await _tokens.GetAsync(new() { Name = "a", BaseUrl = "https://a.test" }));
        }
    }
}
