# Prompt 249: Integrate Razor components into a Windows Forms application

Module 25: Blazor Hybrid, MAUI and desktop applications

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
Native desktop/mobile project. MAUI examples require the .NET 11 MAUI workload and platform SDKs; WPF/WinForms require Windows and WebView2. No browser simulation substitutes for native APIs.

```powershell
cd practical-examples/prompt-249
dotnet restore
dotnet run
```

The native application opens in its own desktop window. The folder is independent: it has no source references to another prompt.

## Try it

1. **Windows Forms BlazorWebView** Use the Razor editor hosted in a real Windows Forms window.
2. **Read the host and service implementation** The Razor UI calls the platform implementation through DI.


## Lesson

A Windows Forms BlazorWebView can mount a Razor component in an HTML host page inside a desktop form.

Form initialization excerpt. Requires WindowsForms BlazorWebView package, Razor SDK/configuration, appropriate namespaces and WebView2. Own/dispose the service provider and control correctly.

The matching infographic is included in this folder and embedded in the running application.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 249
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
