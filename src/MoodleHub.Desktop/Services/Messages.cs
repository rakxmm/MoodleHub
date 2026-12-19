using System.IO;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Hub;

namespace MoodleHub.Desktop.Services
{
    /// <summary>Slovak text for everything that can go wrong.</summary>
    public static class Messages
    {
        public static string For(Exception exception)
            => exception switch
            {
                MoodleLoginFailedException { ErrorCode: "invalidlogin" } => "Nesprávne meno alebo heslo.",
                MoodleInvalidTokenException e => For(new HubError(e.Instance, e.ErrorCode, e.Message, LoginRequired: true)),
                MoodleException e => For(new HubError(e.Instance, e.ErrorCode, e.Message, LoginRequired: false)),
                InstanceRejectedException e => For(e),
                MoodleFileUrlException => "Tento súbor nie je uložený v Moodle, preto ho neviem stiahnuť.",
                IOException or UnauthorizedAccessException => $"Súbor sa nepodarilo uložiť: {exception.Message}",
                _ => $"Niečo sa pokazilo: {exception.Message}",
            };

        public static string For(HubError error)
        {
            if (error.Code == MoodleErrorCodes.NotLoggedIn)
                return $"Do Moodle „{error.Instance}“ nie si prihlásený.";

            if (error.LoginRequired)
                return $"Prihlásenie do „{error.Instance}“ vypršalo. Prihlás sa znova.";

            return error.Code switch
            {
                MoodleErrorCodes.Unreachable => $"Moodle „{error.Instance}“ je nedostupný. Skontroluj pripojenie.",
                MoodleErrorCodes.InsecureConnection => $"Moodle „{error.Instance}“ nemá platný certifikát, preto sa k nemu nepripojím.",
                MoodleErrorCodes.Redirect => $"Moodle „{error.Instance}“ presmeroval na inú adresu. Skopíruj ju z prehliadača.",
                MoodleErrorCodes.Timeout => $"Moodle „{error.Instance}“ neodpovedal včas.",
                MoodleErrorCodes.HttpError or MoodleErrorCodes.InvalidResponse or MoodleErrorCodes.Unexpected
                    => $"Moodle „{error.Instance}“ vrátil chybu.",
                // Moodle's own messages are already in the user's language
                _ => Text.FromHtml(error.Message),
            };
        }

        private static string For(InstanceRejectedException exception)
            => exception.Reason switch
            {
                InstanceRejection.InvalidAddress => "Toto nie je adresa webu. Skopíruj ju z prehliadača, napríklad https://moodle.uniza.sk.",
                InstanceRejection.AlreadyAdded => "Tento Moodle už v zozname máš.",
                InstanceRejection.NotMoodle => "Na tejto adrese som nenašiel Moodle, ku ktorému sa dá pripojiť.",
                InstanceRejection.DifferentAddress => $"Tento Moodle má správnu adresu {exception.ActualAddress}. Ak jej veríš, zadaj ju.",
                InstanceRejection.BrowserLogin => "Tento Moodle používa prihlásenie cez prehliadač (SSO), to zatiaľ neviem.",
                InstanceRejection.ServicesDisabled => "Tento Moodle má vypnutý prístup pre mobilnú aplikáciu. Zapnúť ho môže len jeho správca.",
                InstanceRejection.Configured => "Tento Moodle je v súbore appsettings.json, odstrániť sa dá len tam.",
                _ => exception.Message,
            };
    }
}
