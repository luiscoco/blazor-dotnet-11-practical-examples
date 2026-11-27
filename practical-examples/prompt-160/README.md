# Prompt 160: Expose a secure data API for WebAssembly clients

Module 16: Entity Framework Core and persistence

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
SQLite database catalog.db is created in this folder on first run.

```powershell
cd practical-examples/prompt-160
dotnet restore
dotnet run
```

Open http://localhost:5260. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Sign in and request the protected API** The API enforces Identity authentication before returning data.
2. **Inspect the data access snippets** Follow the real provider, context lifetime, query, and persistence code.


## Lesson

WebAssembly obtains protected data through an authorized backend endpoint. The database and its credentials remain on the server.

The server must also enforce record/tenant access and validate inputs. UI visibility alone does not protect data.

The matching infographic is included in this folder and embedded in the running application.

This example uses ASP.NET Core Identity. Register and confirm an account before using the protected application. Configure a real SMTP server with the Smtp settings described in prompt 171. HTTPS is required.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 160
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
