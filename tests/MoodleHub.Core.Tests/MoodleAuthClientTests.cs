using MoodleHub.Core.Auth;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Models;

namespace MoodleHub.Core.Tests
{
    public class MoodleAuthClientTests
    {
        [Fact]
        public async Task Returns_token_and_sends_credentials_only_in_the_body()
        {
            var handler = FakeHandler.Json("""{"token":"abc","privatetoken":"xyz"}""");

            var token = await new MoodleAuthClient(handler).GetTokenAsync(TestData.Uniza, "student", "p&ss=1");

            Assert.Equal("abc", token);
            var request = Assert.Single(handler.Requests);
            Assert.Equal("https://moodle.example.test/login/token.php", request.Uri.ToString());
            Assert.Equal("student", request.Form["username"]);
            Assert.Equal("p&ss=1", request.Form["password"]);
            Assert.Equal("moodle_mobile_app", request.Form["service"]);
        }

        [Fact]
        public async Task Login_error_is_typed_and_keeps_the_errorcode()
        {
            var handler = FakeHandler.Json(
                """{"error":"Invalid login, please try again","errorcode":"invalidlogin","stacktrace":null}""");

            var e = await Assert.ThrowsAsync<MoodleLoginFailedException>(
                () => new MoodleAuthClient(handler).GetTokenAsync(TestData.Uniza, "student", "wrong"));

            Assert.Equal("invalidlogin", e.ErrorCode);
            Assert.Equal("Invalid login, please try again", e.Message);
        }

        [Fact]
        public async Task Response_without_token_or_error_is_rejected()
        {
            var e = await Assert.ThrowsAsync<MoodleException>(
                () => new MoodleAuthClient(FakeHandler.Json("{}")).GetTokenAsync(TestData.Uniza, "a", "b"));

            Assert.Equal(MoodleErrorCodes.InvalidResponse, e.ErrorCode);
        }

        [Theory]
        [InlineData(1, MoodleLoginType.InApp, true)]
        [InlineData(2, MoodleLoginType.Browser, false)]
        [InlineData(3, MoodleLoginType.EmbeddedBrowser, false)]
        [InlineData(9, MoodleLoginType.Unknown, false)]
        public async Task Detects_login_type(int typeOfLogin, MoodleLoginType expected, bool passwordLogin)
        {
            var handler = FakeHandler.Json(
                $$$"""[{"error":false,"data":{"sitename":"UNIZA","typeoflogin":{{{typeOfLogin}}},"enablewebservices":1,"enablemobilewebservice":1}}]""");

            var config = await new MoodleAuthClient(handler).GetPublicConfigAsync(TestData.Uniza);

            Assert.Equal(expected, config.LoginType);
            Assert.Equal(passwordLogin, config.PasswordLoginSupported);
        }

        [Fact]
        public async Task Public_config_error_is_reported()
        {
            var handler = FakeHandler.Json("""[{"error":true,"exception":{"message":"Disabled","errorcode":"servicenotavailable"}}]""");

            var e = await Assert.ThrowsAsync<MoodleException>(
                () => new MoodleAuthClient(handler).GetPublicConfigAsync(TestData.Uniza));

            Assert.Equal("servicenotavailable", e.ErrorCode);
        }
    }
}
