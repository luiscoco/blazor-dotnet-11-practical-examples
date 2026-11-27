# Prompt 151: Connect a Blazor Web App to SQLite using EF Core 11

Module 16: Entity Framework Core and persistence

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
SQLite database catalog.db is created in this folder on first run.

```powershell
cd practical-examples/prompt-151
dotnet restore
dotnet run
```

Open http://localhost:5251. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Add a record and restart the app** SQLite retains the record on disk.
2. **Inspect the data access snippets** Follow the real provider, context lifetime, query, and persistence code.


## Lesson

The SQLite provider stores relational data in a local database file. A context factory gives server-side components short-lived contexts for individual operations.

Use the matching EF Core 11 SQLite provider. This code runs on the server, not in browser WebAssembly.

The matching infographic is included in this folder and embedded in the running application.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 151
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
