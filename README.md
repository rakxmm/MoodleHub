# MoodleHub

Several Moodle instances in one place: courses, deadlines, grades, assignments and materials.
There is a Windows app and a local API, both on top of the same library.

- `src/MoodleHub.Core`: Moodle client and the aggregator, no ASP.NET dependencies
- `src/MoodleHub.Storage`: encrypted token file shared by the app and the API
- `src/MoodleHub.Desktop`: Windows app (WPF)
- `src/MoodleHub.Api`: HTTP API on localhost
- `tests`: tests, no network needed

Where to start reading:

- `MoodleHubService` (courses, deadlines, grades, materials) and `AccountService` (login, instances) are what
  the app and the API call. Both use one `MoodleClient` per instance.
- `BaseMoodleClient` sends requests and turns Moodle errors into exceptions, `MoodleClient` only lists the functions.
- A new page in the app extends `HubPageViewModel<TItem, TRow>`: say where the items come from and how they look
  as rows, the base class does loading, errors and background updates. Tabs of a course extend `DataCoursePart`.

Planned features are in [ROADMAP.md](ROADMAP.md), the look of the app is described in [DESIGN.md](DESIGN.md).

## Windows app

Needs the .NET 10 SDK. The API does not have to run.

```
dotnet run --project src/MoodleHub.Desktop
```

To get a program you can start with a double click, publish it and open `publish/MoodleHub.exe`:

```
dotnet publish src/MoodleHub.Desktop -r win-x64 --self-contained false -p:PublishSingleFile=true -o publish
```

- Log in under Nastavenia. A login made through the API works here too, and the other way round.
- Files are saved to `Downloads/MoodleHub/<course>` and opened. Programs, scripts and HTML are only shown in
  their folder. Existing files are never overwritten.
- A page opened before shows its old data at once and is updated in the background, only if something changed.
  The old data live in memory, so after a restart they are loaded again.
- Light, dark or automatic mode is remembered.
- Ctrl+F search, F5 refresh, Ctrl+1 to 3 pages, Ctrl+, settings.

## API

Needs the .NET 10 SDK.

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

In the Windows app: Nastavenia, Pridať ďalší Moodle, paste the address and log in. The app checks first that it is a
Moodle it can use. The API sees added instances after a restart.

Or in the configuration file:

1. Add it to `src/MoodleHub.Api/appsettings.json`, build and restart. The Windows app uses the same file
   (the published one has its own copy next to `MoodleHub.exe`):

   ```json
   "Instances": [
     { "Name": "uniza", "BaseUrl": "https://moodle.uniza.sk" },
     { "Name": "other", "BaseUrl": "https://moodle.example.sk" }
   ]
   ```

   Names may contain letters, digits, `-` and `_`. The URL must be https.
2. Instances with a browser (SSO) login are detected but not supported yet. The app says so when you log in,
   the API shows it as `passwordLoginSupported: false` in `GET /instances/other/public-config`.
3. Log in to it.

## API errors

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

## Tests

```
dotnet test
```
