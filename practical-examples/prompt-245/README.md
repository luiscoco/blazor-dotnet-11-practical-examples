# Prompt 245: Implement native file selection and upload

Module 25: Blazor Hybrid, MAUI and desktop applications

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
Native desktop/mobile project. MAUI examples require the .NET 11 MAUI workload and platform SDKs; WPF/WinForms require Windows and WebView2. No browser simulation substitutes for native APIs.

```powershell
cd practical-examples/prompt-245
dotnet restore
dotnet run --framework net11.0-windows10.0.19041.0
```

The native application opens in its own desktop window. The folder is independent: it has no source references to another prompt.

## Try it

1. **Native file selection** Choose a real file in the operating-system picker; configure the real upload endpoint to send it.
2. **Read the host and service implementation** The Razor UI calls the platform implementation through DI.


## Lesson

Native file selection returns a FileResult. Stream its content to an authenticated upload endpoint instead of assuming a usable filesystem path.

Async UI-handler excerpt using MAUI FilePicker and configured HttpClient. Server validates size/type/content and generates storage names. Do not trust the supplied filename.

The matching infographic is included in this folder and embedded in the running application.

On this Windows workspace the default native target is Windows. To build Android on a configured machine, run `dotnet build -p:EnableAndroid=true -f net11.0-android`. Install the corresponding platform workload first.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 245
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
