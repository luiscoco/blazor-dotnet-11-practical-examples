# Prompt 173: Build user registration and email verification workflows

Module 18: Authentication and identity management

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
Requires a real SMTP service for confirmation and password reset. Set Smtp:Host, Smtp:Port, Smtp:Username, Smtp:Password and Smtp:From with dotnet user-secrets. Run over HTTPS for authentication and passkeys.

```powershell
cd practical-examples/prompt-173
dotnet restore
dotnet run
```

Open http://localhost:5273. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Register** Configure real SMTP settings. An unconfirmed account cannot bypass the confirmation requirement.
2. **Resend confirmation** Compare the actual account state, response, or authorization result.


## Lesson

Registration and confirmation are separate steps. Identity generates a time-limited confirmation token and validates it when the user follows the link.

Use trusted confirmation URLs, correct token encoding/decoding and generic public responses where account enumeration is a concern.

The matching infographic is included in this folder and embedded in the running application.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 173
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
