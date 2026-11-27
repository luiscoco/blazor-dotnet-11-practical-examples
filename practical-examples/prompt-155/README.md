# Prompt 155: Create and apply EF Core database migrations

Module 16: Entity Framework Core and persistence

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
SQLite database catalog.db is created in this folder on first run.

```powershell
cd practical-examples/prompt-155
dotnet restore
dotnet run
```

Open http://localhost:5255. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Apply the included migrations and add a product** The schema and migration history are created by EF migrations.
2. **Inspect the data access snippets** Follow the real provider, context lifetime, query, and persistence code.


## Lesson

Migrations describe schema changes in versioned source. Applying them updates the database to the model's expected schema.

Use matching EF Core tooling and the Design package. Review deployment SQL and apply production changes through a controlled deployment process.

The matching infographic is included in this folder and embedded in the running application.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 155
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
