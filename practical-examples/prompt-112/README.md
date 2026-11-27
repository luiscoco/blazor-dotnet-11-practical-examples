# Prompt 112: Compare dependency injection lifetimes in Server and WebAssembly

Module 12: Dependency injection, configuration and environments

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.


```powershell
cd practical-examples/prompt-112
dotnet restore
dotnet run
```

Open http://localhost:5212. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Compare the two actual runtime panels** The renderer and browser flag confirm which DI container is being observed.
2. **Open another browser tab** The server singleton remains process-wide; the browser container is a new instance.


## Lesson

The same registration has different practical lifetimes: an Interactive Server circuit has its own scope, while client-side WebAssembly scoped services behave like per-app singletons.

Static SSR uses request scopes. Server circuits have their own scopes. Each browser tab runs its own WebAssembly app; tabs do not share DI object instances.

The matching infographic is included in this folder and embedded in the running application.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 112
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
