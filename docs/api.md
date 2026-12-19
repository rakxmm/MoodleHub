# MoodleHub API

The same data as in the app, over HTTP on this computer. It shares logins with the app.

## Run it

Download it from the [releases page](https://github.com/rakxmm/MoodleHub/releases/latest) and start `MoodleHub.Api`,
or run it from the source:

```
dotnet run --project src/MoodleHub.Api
```

Open <http://localhost:5180> for the API reference (Scalar). Example requests are in
`src/MoodleHub.Api/MoodleHub.Api.http`.

Log in once per instance:

```
POST http://localhost:5180/instances/uniza/login
Content-Type: application/json

{ "username": "...", "password": "..." }
```

The password is only used to get a token and is never stored. When Moodle rejects the token later,
endpoints answer 401 and you log in again.

## Add another instance

Add it in the Windows app and restart the API, or write it to `appsettings.json` and restart:

```json
"Instances": [
  { "Name": "uniza", "BaseUrl": "https://moodle.uniza.sk" },
  { "Name": "other", "BaseUrl": "https://moodle.example.sk" }
]
```

Names may contain letters, digits, `-` and `_`. The URL must be https. Then log in to it.
Instances with a browser (SSO) login are not supported yet, `GET /instances/other/public-config` shows them as
`passwordLoginSupported: false`.

## Errors

- `/courses`, `/deadlines`, `/grades` and `/materials/search` answer 200 with
  `{ "items": [...], "errors": [...] }` even when an instance fails. An instance that fails or is
  logged out is listed in `errors`, the others still return their data.
- `/instances/{name}/...` answer with ProblemDetails: 401 log in (again), 403 Moodle does not let you
  see it (e.g. a course with hidden grades), 404 unknown instance, 400 bad input or refused file URL,
  502 the Moodle instance failed.

## Settings

| Setting | Default | Meaning |
|---|---|---|
| `Port` | 5180 | Port on localhost |
| `DataDirectory` | `%LOCALAPPDATA%\MoodleHub` | Where tokens and encryption keys are kept |
| `Moodle:ContentCacheMinutes` | 10 | How long course contents are cached, 0 turns the cache off |
| `Moodle:MaxParallelInstances` | 4 | Instances queried at the same time |
| `Moodle:MaxParallelRequestsPerInstance` | 4 | Web service requests sent to one instance at the same time |
| `Moodle:RequestTimeoutSeconds` | 30 | Timeout of one request |

## Security

- **The API has no authentication.** It listens on loopback only, and this is fixed in code, so
  `ASPNETCORE_URLS` does not change it. Do not expose it through a reverse proxy or a tunnel: anyone who
  reaches it can read your Moodle data. Other programs on this computer can reach it too.
- Requests with a `Host` other than localhost are refused, which protects against DNS rebinding.
- Tokens are encrypted with ASP.NET Core Data Protection. On Windows the keys are protected by DPAPI for
  your account. On Linux and macOS the keys are plain files, so protect the data directory.
- A token is only added to URLs of `{BaseUrl}/webservice/pluginfile.php`, and redirects are never followed.
- A stored token is bound to the instance's `BaseUrl`. After changing the URL you have to log in again.
