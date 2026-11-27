# Prompt 280: Build a production-style Blazor 11 SaaS application combining Identity, EF Core, QuickGrid, multiple render modes, SignalR, AI integration, automated tests and container deployment

Module 28: Latest .NET 11 improvements, migration and final project

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
Requires your own real SMTP and Azure OpenAI configuration. Follow docs/PROVIDERS.md from the repository root. HTTPS, a working email provider and confirmed accounts are required.

```powershell
cd practical-examples/prompt-280
dotnet restore
dotnet run
```

Open http://localhost:5380. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Register, confirm email, sign in, and open the workspace** Owner-filtered projects, QuickGrid, SignalR updates, and real Azure assistance work together.
2. **Read the implementation alongside the infographic** The source excerpts identify the exact .NET 11 API and its observable role.


## Lesson

Assemble the course features into a tenant-aware SaaS workflow: authenticated CRUD, EF persistence, QuickGrid, appropriate render modes, real-time updates and governed AI assistance.

Integration blueprint, not a complete app. Map actual endpoints into the protected group, enforce tenant/resource access server-side, require approval for consequential AI tools and verify backup/recovery and deployment behavior.

The matching infographic is included in this folder and embedded in the running application.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 280
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
