# Prompt 235: Store application data in IndexedDB using JavaScript interoperability

Module 24: Progressive Web Apps and offline functionality

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
Standalone WebAssembly PWA. Offline app-shell caching must be tested using a published build served over HTTPS or localhost. For synchronization configure a real API URL in wwwroot/appsettings.json.

```powershell
cd practical-examples/prompt-235
dotnet restore
dotnet run
```

Open http://localhost:5335. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **IndexedDB persistence** Save text, reload the app, then read the actual stored catalog.
2. **Inspect browser state** The values come from the real browser APIs and this application origin.


## Lesson

IndexedDB stores structured browser data asynchronously. Complete writes only when the transaction succeeds.

C# and JS excerpts. db, schema upgrade/open logic and product are prerequisites. Handle quota/storage eviction and disposal; no secrets or guaranteed permanent storage.

The matching infographic is included in this folder and embedded in the running application.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 235
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
