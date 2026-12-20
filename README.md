# MoodleHub

All your Moodle sites in one Windows app: courses, deadlines, grades and materials in one place.
Made for students of the University of Žilina, works with any Moodle that allows its mobile app.

![Overview with the next deadlines and all courses](docs/images/overview.png)

## What it does

- **Next deadlines first**, from all Moodle sites together, sorted by time
- **All courses** with their contents, assignments and grades
- **Search** in the names of materials and files of all courses at once
- **Forums and announcements** with their discussions and attachments, and you can reply
- **Submits files to assignments**, after you confirm what is going to be sent
- **Opens files with one click** and saves them to `Downloads`
- **Instant pages:** shows what it already knows and updates it in the background
- **Light and dark mode, Slovak and English**
- **Updates itself** from the releases on GitHub

| A course | Its assignments |
|---|---|
| ![Contents of a course in dark mode](docs/images/course-dark.png) | ![Assignments of a course in dark mode](docs/images/assignments-dark.png) |

The pictures show invented data.

## Download

Get the latest version from the [releases page](https://github.com/rakxmm/MoodleHub/releases/latest):

| System | File |
|---|---|
| **Windows** | `MoodleHub-windows-x64.zip` |
| Windows on ARM | `MoodleHub-windows-arm64.zip` |

Unpack it and start `MoodleHub.exe`. Nothing else has to be installed. The app is not signed, so Windows may warn
you before the first start.

From version 1.1.0 on, the app updates itself: it looks at GitHub when it starts, downloads a new version in the
background and installs it at the next start. You can turn it off in the settings. Version 1.0.0 cannot do it yet,
so replace it by hand once.

## First start

1. Log in under **Nastavenia**. The app starts in Slovak, you can switch it to English on the same page.
2. To add another Moodle, paste its address there. The app checks first that it can use it.

Moodle sites with a browser (SSO) login are not supported yet.

| Keys | |
|---|---|
| Ctrl+F | Search |
| F5 | Refresh |
| Ctrl+1, 2, 3 | Overview, deadlines, grades |
| Ctrl+, | Settings |

## Is it safe?

- Your **password is never stored**. It is sent only to your Moodle, which returns an access token.
- The **token is encrypted** and only your Windows account can read it.
- The app talks only to the Moodle sites in your settings, and to GitHub to look for a new version. There is no
  server in between and no tracking.
- An update comes only from the releases of this repository, and only a file with the hash GitHub shows is installed.
- Downloaded programs, scripts and HTML files are never started, only shown in their folder.

## For developers

You need the .NET 10 SDK.

```
dotnet run --project src/MoodleHub.Desktop
dotnet test
```

| Project | |
|---|---|
| `src/MoodleHub.Core` | Moodle client and the code that joins several sites |
| `src/MoodleHub.Storage` | Encrypted tokens and settings on the disk |
| `src/MoodleHub.Desktop` | The Windows app (WPF) |
| `src/MoodleHub.Api` | The same data as a local [HTTP API](docs/api.md) for Windows, Linux and macOS |
| `tests` | Tests, they need no network |

Where to start reading:

- `MoodleHubService` (courses, deadlines, grades, materials) and `AccountService` (login, instances) are what
  the app and the API call. Both use one `MoodleClient` per instance.
- `BaseMoodleClient` sends requests and turns Moodle errors into exceptions, `MoodleClient` only lists the functions.
- A new page in the app extends `HubPageViewModel<TItem, TRow>`: say where the items come from and how they look
  as rows, the base class does loading, errors and background updates. Tabs of a course extend `DataCoursePart`.
- To add a language, extend `Strings` and add it to `AppLanguage`, `LanguageService` and the settings page.

To release a version, push a tag. Installed apps update themselves to it. GitHub runs the tests, builds all downloads and publishes them:

```
git tag v1.0.1
git push origin v1.0.1
```

Planned features are in [ROADMAP.md](ROADMAP.md), the look of the app is described in [DESIGN.md](DESIGN.md).
