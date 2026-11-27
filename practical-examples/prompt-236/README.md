# Prompt 236: Queue offline changes and synchronize when connectivity returns

Module 24: Progressive Web Apps and offline functionality

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
Standalone WebAssembly PWA. Offline app-shell caching must be tested using a published build served over HTTPS or localhost. For synchronization configure a real API URL in wwwroot/appsettings.json.

```powershell
cd practical-examples/prompt-236
dotnet restore
dotnet run
```

Open http://localhost:5336. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Durable offline outbox** Queue a change while offline; synchronize when the real backend is available.
2. **Inspect browser state** The values come from the real browser APIs and this application origin.


## Lesson

An outbox stores changes durably before transmission. Retry uses a stable operation ID so the server can deduplicate requests.

Application contract and caller excerpts. outbox is an app-defined IndexedDB abstraction. navigator.onLine is a hint, not proof an API is reachable; background sync availability varies.

The matching infographic is included in this folder and embedded in the running application.

Start the durable sync backend in a second terminal: `dotnet run --project SyncApi/SyncApi.csproj --urls http://localhost:7001`. The example allows CORS only from its own localhost port. Production must use HTTPS and per-user authorization. Conflicts retain the operation for explicit review.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 236
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
