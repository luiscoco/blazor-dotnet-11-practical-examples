# Prompt 234: Implement an offline-first product catalog

Module 24: Progressive Web Apps and offline functionality

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
Standalone WebAssembly PWA. Offline app-shell caching must be tested using a published build served over HTTPS or localhost. For synchronization configure a real API URL in wwwroot/appsettings.json.

```powershell
cd practical-examples/prompt-234
dotnet restore
dotnet run
```

Open http://localhost:5334. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Offline-first catalog** Save a local record, reload it offline, then synchronize with the real backend when configured.
2. **Inspect browser state** The values come from the real browser APIs and this application origin.


## Lesson

An offline-first catalog can display a local snapshot while attempting a network refresh. Store the successful refresh for the next visit.

Explicit application pseudocode using app-defined interfaces, not built-in Blazor APIs. Handle a missing snapshot, show freshness time and distinguish stale data from current availability.

The matching infographic is included in this folder and embedded in the running application.

Start the durable sync backend in a second terminal: `dotnet run --project SyncApi/SyncApi.csproj --urls http://localhost:7001`. The example allows CORS only from its own localhost port. Production must use HTTPS and per-user authorization. Conflicts retain the operation for explicit review.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 234
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
