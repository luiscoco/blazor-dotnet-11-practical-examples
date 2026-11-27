# Prompt 147: Configure resilient HTTP requests using retries and backoff

Module 15: HTTP communication, REST APIs and remote data

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.


```powershell
cd practical-examples/prompt-147
dotnet restore
dotnet run
```

Open http://localhost:5247. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Run the HTTP retry probe** The response reports three attempts after two real 503 errors and backoff.
2. **Inspect the request implementation** The cancellation, authentication, or streaming behavior is in the actual code.


## Lesson

A resilience handler combines policies such as retries, timeout and circuit breaking around outgoing HTTP calls. Retry policy must respect operation semantics.

Requires Microsoft.Extensions.Http.Resilience. ProductsClient is app-defined; configure its base address separately. Design idempotency before enabling write retries.

The matching infographic is included in this folder and embedded in the running application.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 147
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
