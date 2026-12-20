using System.Text;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Hub;

namespace MoodleHub.Core.Tests
{
    public class SubmissionTests
    {
        private const string Upload = "/webservice/upload.php";
        private const string Save = "mod_assign_save_submission";
        private const string SubmitForGrading = "mod_assign_submit_for_grading";

        private string _options = "";
        private string _configs = "";
        private string _attempt = "\"canedit\":true";
        private string _plugins = "";
        private string _uploadAnswer = """[{"itemid":77,"filename":"NAME"}]""";
        private string _saveAnswer = "[]";
        private string _savedFiles = """{"filename":"a.pdf"}""";
        private bool _isSaved;

        private readonly FakeHandler _handler;

        public SubmissionTests()
        {
            _handler = new FakeHandler(x => FakeHandler.JsonResponse(Respond(x)));
        }

        private static string Config(string plugin, string name, string value)
            => $$""",{"plugin":"{{plugin}}","subtype":"assignsubmission","name":"{{name}}","value":"{{value}}"}""";

        private static string OnlineText(string text)
            => $$""",{"type":"onlinetext","editorfields":[{"name":"onlinetext","text":"{{text}}","format":1}]}""";

        private string Respond(RecordedRequest request)
        {
            if (request.Uri.AbsolutePath == Upload)
                return _uploadAnswer.Replace("NAME", request.Body.Split("filename=\"")[1].Split('"')[0]);

            switch (request.Function)
            {
                case "mod_assign_get_assignments":
                    return $$"""
                    {"courses":[{"id":5,"assignments":[{"id":9,"cmid":19,"name":"Project"{{_options}},"configs":[
                      {"plugin":"file","subtype":"assignsubmission","name":"enabled","value":"1"}{{_configs}},
                      {"plugin":"comments","subtype":"assignsubmission","name":"enabled","value":"1"},
                      {"plugin":"editpdf","subtype":"assignfeedback","name":"enabled","value":"1"}]}]}]}
                    """;
                case "mod_assign_get_submission_status":
                    var files = _isSaved ? _savedFiles : """{"filename":"old.pdf"}""";
                    return $$"""
                    {"lastattempt":{{{_attempt}},"submission":{"id":1,"status":"new","plugins":[
                      {"type":"file","name":"Files","fileareas":[{"area":"submission_files","files":[{{files}}]}]}{{_plugins}}]} } }
                    """;
                case Save:
                    _isSaved = true;
                    return _saveAnswer;
                default:
                    return "[]";
            }
        }

        private async Task SubmitAsync(bool acceptStatement = false, params string[] names)
        {
            var files = names.Select(x => new SubmissionFile(x, 4, () => new MemoryStream(Encoding.UTF8.GetBytes("data")))).ToList();
            await new SubmissionSender(TestData.Client(_handler)).SendAsync(5, 9, files, acceptStatement, default);
        }

        private async Task<SubmissionRejection> RejectAsync(bool acceptStatement = false, params string[] names)
            => (await Assert.ThrowsAsync<SubmissionRejectedException>(() => SubmitAsync(acceptStatement, names))).Reason;

        private IReadOnlyList<string> Steps
            => _handler.Requests.Select(x => x.Uri.AbsolutePath == Upload ? Upload : x.Function).ToList();

        private RecordedRequest Request(string step)
            => _handler.Requests[Steps.ToList().IndexOf(step)];

        [Fact]
        public async Task Files_are_uploaded_together_and_saved()
        {
            _savedFiles = """{"filename":"a.pdf"},{"filename":"Riešenie č. 2.pdf"}""";

            await SubmitAsync(names: ["a.pdf", "Riešenie č. 2.pdf"]);

            var uploads = _handler.Requests.Where(x => x.Uri.AbsolutePath == Upload).ToList();
            Assert.Equal(2, uploads.Count);
            Assert.Equal("", uploads[0].Uri.Query);
            Assert.Contains("name=\"token\"\r\n\r\ntoken-uniza\r\n", uploads[0].Body);
            Assert.Contains("name=\"itemid\"\r\n\r\n0\r\n", uploads[0].Body);
            Assert.Contains("name=\"itemid\"\r\n\r\n77\r\n", uploads[1].Body);
            Assert.Contains("form-data; name=\"file\"; filename=\"Riešenie č. 2.pdf\"\r\n\r\ndata\r\n", uploads[1].Body);

            var save = Request(Save).Form;
            Assert.Equal(("9", "77"), (save["assignmentid"], save["plugindata[files_filemanager]"]));
            Assert.DoesNotContain("plugindata[onlinetext_editor][text]", save.Keys);
            Assert.DoesNotContain(SubmitForGrading, Steps);
        }

        [Fact]
        public async Task Draft_is_submitted_as_the_last_step()
        {
            _options = ""","submissiondrafts":1,"requiresubmissionstatement":1,"submissionstatement":"My own work" """;

            await SubmitAsync(acceptStatement: true, "a.pdf");

            Assert.Equal(SubmitForGrading, Steps[^1]);
            Assert.Equal("1", _handler.Requests[^1].Form["acceptsubmissionstatement"]);
        }

        [Fact]
        public async Task Draft_is_not_submitted_when_a_file_is_missing_in_it()
        {
            _options = ""","submissiondrafts":1""";
            _savedFiles = "";

            Assert.Equal(SubmissionRejection.FilesMissing, await RejectAsync(names: "a.pdf"));

            Assert.Contains(Save, Steps);
            Assert.DoesNotContain(SubmitForGrading, Steps);
        }

        [Fact]
        public async Task Empty_text_is_sent_when_the_assignment_accepts_one()
        {
            _configs = Config("onlinetext", "enabled", "1");
            _plugins = OnlineText("");

            await SubmitAsync(names: "a.pdf");

            Assert.Equal("", Request(Save).Form["plugindata[onlinetext_editor][text]"]);
        }

        [Fact]
        public async Task Text_written_before_is_never_overwritten()
        {
            _plugins = OnlineText("<p>My text</p>");

            Assert.Equal(SubmissionRejection.NotPossible, await RejectAsync(names: "a.pdf"));
            AssertNothingSent();
        }

        [Theory]
        [InlineData("\"canedit\":false", "", "")]
        [InlineData("\"canedit\":true,\"locked\":true", "", "")]
        [InlineData("\"canedit\":true", ",\"nosubmissions\":1", "")]
        [InlineData("\"canedit\":true", "", ",{\"plugin\":\"mahara\",\"subtype\":\"assignsubmission\",\"name\":\"enabled\",\"value\":\"1\"}")]
        public async Task Closed_or_unsupported_assignment_is_refused(string attempt, string options, string configs)
        {
            (_attempt, _options, _configs) = (attempt, options, configs);

            Assert.Equal(SubmissionRejection.NotPossible, await RejectAsync(names: "a.pdf"));
            AssertNothingSent();
        }

        [Theory]
        [InlineData("maxfilesubmissions", "1", SubmissionRejection.TooManyFiles)]
        [InlineData("maxsubmissionsizebytes", "3", SubmissionRejection.FileTooBig)]
        [InlineData("filetypeslist", ".zip,.docx", SubmissionRejection.WrongFileType)]
        public async Task Limits_are_checked_before_the_upload(string name, string value, SubmissionRejection expected)
        {
            _configs = Config("file", name, value);

            Assert.Equal(expected, await RejectAsync(names: ["a.pdf", "b.PDF"]));
            AssertNothingSent();
        }

        [Theory]
        [InlineData("maxsubmissionsizebytes", "0")]
        [InlineData("filetypeslist", ".pdf .zip")]
        [InlineData("filetypeslist", "document,.zip")]
        public async Task Files_within_the_limits_are_sent(string name, string value)
        {
            _configs = Config("file", name, value);

            await SubmitAsync(names: "a.pdf");

            Assert.Contains(Save, Steps);
        }

        [Fact]
        public async Task Statement_has_to_be_accepted()
        {
            _options = ""","requiresubmissionstatement":1""";

            Assert.Equal(SubmissionRejection.StatementNotAccepted, await RejectAsync(names: "a.pdf"));
            AssertNothingSent();
        }

        [Theory]
        [InlineData("""[{"filename":"a.pdf","errortype":"fileoversized","error":"Too big"}]""", "fileoversized", "Too big")]
        [InlineData("""{"error":"No permission","errorcode":"nopermissions"}""", "nopermissions", "No permission")]
        public async Task Refused_upload_is_an_error_and_nothing_is_saved(string answer, string code, string message)
        {
            _uploadAnswer = answer;

            var e = await Assert.ThrowsAnyAsync<MoodleException>(() => SubmitAsync(names: "a.pdf"));

            Assert.Equal((code, message), (e.ErrorCode, e.Message));
            Assert.DoesNotContain(Save, Steps);
        }

        [Fact]
        public async Task Refused_submission_is_an_error()
        {
            _options = ""","submissiondrafts":1""";
            _saveAnswer = """[{"item":"The due date has passed","itemid":9,"warningcode":"couldnotsavesubmission","message":"Could not save submission."}]""";

            var e = await Assert.ThrowsAsync<MoodleException>(() => SubmitAsync(names: "a.pdf"));

            Assert.Equal(("couldnotsavesubmission", "Could not save submission. The due date has passed"), (e.ErrorCode, e.Message));
            Assert.DoesNotContain(SubmitForGrading, Steps);
        }

        private void AssertNothingSent()
            => Assert.DoesNotContain(Steps, x => x == Upload || x == Save || x == SubmitForGrading);
    }
}
