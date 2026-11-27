# Prompt 256: Configure a scalable Blazor Server deployment with Kubernetes and SignalR

Module 26: Deployment, cloud integration and observability

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
Cloud examples require an actual account, resource identifiers and credentials. Deployment scripts take explicit target parameters. No resources are provisioned automatically.

```powershell
cd practical-examples/prompt-256
dotnet restore
dotnet run
```

Open http://localhost:5356. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Kubernetes and SignalR** Review the deployment, ingress, affinity, and SignalR configuration before applying to your real cluster.
2. **Compare the running host with the deployment snippets** The page shows the real host state; deployment requires your actual target infrastructure.


## Lesson

Interactive Server circuit state is tied to a server process. Scale-out needs affinity, connection-aware routing and a deployment strategy.

Annotations are controller-specific. SignalR backplanes route messages; they do not replicate live Blazor component/circuit memory. Share Data Protection keys and coordinate graceful shutdown.

The matching infographic is included in this folder and embedded in the running application.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 256
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
