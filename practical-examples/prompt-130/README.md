# Prompt 130: Restore interactive Server component state after circuit pause and resume

Module 13: State management and persistence

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.


```powershell
cd practical-examples/prompt-130
dotnet restore
dotnet run
```

Open http://localhost:5230. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Enter a draft and pause the circuit** Browser-owned controls still work after disconnecting the server circuit.
2. **Resume without reloading** The serializable PersistentState draft is restored within the retained circuit.


## Lesson

Serializable persisted component state can participate in configured Interactive Server circuit pause/resume. It avoids depending solely on live object memory.

Restoration requires retained, serializable, eligible persisted state under the configured storage policy. A full-page refresh starts a new circuit and does not restore the paused circuit.

The matching infographic is included in this folder and embedded in the running application.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 130
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
