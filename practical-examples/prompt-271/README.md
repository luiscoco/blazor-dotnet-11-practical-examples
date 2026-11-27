# Prompt 271: Upgrade an existing .NET 10 Blazor Web App to .NET 11 and resolve breaking changes

Module 28: Latest .NET 11 improvements, migration and final project

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.


```powershell
cd practical-examples/prompt-271
dotnet restore
dotnet run
```

Open http://localhost:5371. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Compare the baseline with Example.csproj and global.json** The concrete target framework and SDK changes are visible.
2. **Verify the migrated interaction** The revised application executes on the actual .NET 11 runtime.


## Lesson

An upgrade includes the SDK, target frameworks, packages and changed runtime behavior. A successful build is only the first checkpoint.

Follow the .NET 10-to-11 migration guide. Preserve required UseAntiforgery middleware, review custom validators and test production hosting before rollout.

The matching infographic is included in this folder and embedded in the running application.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 271
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
