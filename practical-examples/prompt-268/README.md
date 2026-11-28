# Prompt 268: Build a retrieval-augmented generation (RAG) chatbot with source citations

Module 27: AI-powered Blazor and agentic user interfaces

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
Requires your own real Azure OpenAI deployment. Follow [provider setup](../../docs/PROVIDERS.md). The SDK uses the Azure OpenAI v1 Responses endpoint; the provided versioned Responses URL is also recorded in PROVIDER.md.

```powershell
cd practical-examples/prompt-268
dotnet restore
dotnet run
```

Open http://localhost:5368. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Ask a question about the provided corpus** The retrieval code supplies matching source excerpts; the answer includes source citations.
2. **Inspect the transport and provider snippets** These examples require the configured real Azure OpenAI deployment and do not synthesize provider answers.


## Lesson

A RAG answer should reference retrieved documents the user is allowed to access. Map citations to verified retrieval IDs rather than accepting invented model URLs.

Application contract and renderer excerpts. Validate URL schemes/domains, encode text and reject unknown document IDs. A cited link alone does not prove the generated claim is supported.

The matching infographic is included in this folder and embedded in the running application.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 268
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
