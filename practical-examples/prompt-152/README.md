# Prompt 152: Connect a server-side Blazor application to SQL Server

Module 16: Entity Framework Core and persistence

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
Requires SQL Server. Set ConnectionStrings:Catalog with dotnet user-secrets before running.

```powershell
cd practical-examples/prompt-152
dotnet restore
dotnet run
```

Open http://localhost:5252. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Configure SQL Server and check the connection** A real SQL Server connection succeeds or reports its actual failure.
2. **Inspect the data access snippets** Follow the real provider, context lifetime, query, and persistence code.


## Lesson

The SQL Server provider connects a server-side data layer to SQL Server. Configuration supplies the connection information instead of embedding it in a component.

Install the matching EF Core provider. Keep credentials in server-only configuration or a secret store.

The matching infographic is included in this folder and embedded in the running application.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 152
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
