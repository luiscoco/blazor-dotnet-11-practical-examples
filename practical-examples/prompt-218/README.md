# Prompt 218: Create end-to-end browser tests using Playwright

Module 22: Unit testing, integration testing and debugging

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.


```powershell
cd practical-examples/prompt-218
dotnet restore
dotnet run
```

Open http://localhost:5318. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Start this app, then run the Playwright project** The browser test navigates and interacts with the running app.
2. **Open the test snippets and run the command** The assertions are part of this independent application.


## Lesson

Playwright drives a real browser and checks the user-visible result across the app's hosting and rendering layers.

Install Microsoft.Playwright and its browser binaries. Use your actual app URL and valid test HTTPS setup. Start the app separately; this is a test method excerpt.

The matching infographic is included in this folder and embedded in the running application.

## Browser tests

Start the app in one terminal. In another, run `dotnet build Tests/Tests.csproj`, then `pwsh Tests/bin/Debug/net11.0/playwright.ps1 install chromium`. Set `$env:EXAMPLE_BASE_URL="http://localhost:5318"`, then run `dotnet test Tests/Tests.csproj`. Browser tests need Playwright Chromium installed and the running app. The accessibility test also downloads the pinned axe-core script.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 218
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

Browser tests wait for the interactive renderer before clicking. Install the Playwright browser matching the test package, or optionally set PLAYWRIGHT_CHROMIUM_EXECUTABLE to a compatible executable. Prompt 219 includes its pinned axe-core library under Tests.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
