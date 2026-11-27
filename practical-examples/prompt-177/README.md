# Prompt 177: Authenticate enterprise users through Microsoft Entra ID

Module 18: Authentication and identity management

[Matching infographic](wwwroot/lesson/infographic.png)

## Run

Prerequisite: .NET SDK 11.0.100 or a later compatible .NET 11 SDK.
Requires a real SMTP service for confirmation and password reset. Set Smtp:Host, Smtp:Port, Smtp:Username, Smtp:Password and Smtp:From with dotnet user-secrets. Run over HTTPS for authentication and passkeys.

```powershell
cd practical-examples/prompt-177
dotnet restore
dotnet run
```

Open http://localhost:5277. Stop with Ctrl+C. The folder is independent: it has no source references to another prompt.

## Try it

1. **Enterprise sign-in** Configure the real Entra authority, client ID, client secret, and redirect URI before using the external provider.
2. **Linked external accounts** Compare the actual account state, response, or authorization result.


## Lesson

Microsoft.Identity.Web integrates a server-side web app with Microsoft Entra ID using OpenID Connect and an application cookie.

Requires Microsoft.Identity.Web. This is the server web-app pattern; browser WebAssembly uses a suitable MSAL/public-client flow and must not receive client secrets.

The matching infographic is included in this folder and embedded in the running application.

For enterprise sign-in, configure Oidc:Authority (Entra tenant v2.0 authority for prompt 177), Oidc:ClientId and Oidc:ClientSecret. Register the HTTPS /signin-oidc redirect URI with the actual provider.

## Embedded lesson reference

The application displays its infographic, action/result guide, and readable excerpts from its own implementation. See [LESSON.md](LESSON.md). Open the infographic at full size from its in-app image link.

From the repository root:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 177
~~~

Use the .NET 11 SDK and the run instructions above. Keep the complete application folder, including Learning and wwwroot/lesson.

## Verification

See the [verification scope](../../docs/VALIDATION.md). External providers and native permissions have separate prerequisites.

## Coloured code and complete files

The embedded snippets use local syntax colours for keywords, strings, numbers, comments and markup. Use **Wrap long lines** to switch between horizontal scrolling and wrapping.

Choose **Open full file** for a complete file, or [browse the coloured source files](wwwroot/lesson/source/index.html). The full-file browser provides search, copying, wrapping and source downloads. It can also be opened directly from this folder without starting the app.

C#, Razor, JavaScript, CSS, JSON, XML/XAML/MSBuild, YAML, PowerShell and Dockerfiles use language-aware colours. Source files have consistent indentation and editor settings. Open this application folder in VS Code to use its semantic-highlighting and format-on-save preferences.

Generated snapshots and third-party libraries keep their supplied representation. Server configuration values and credentials are excluded from the public source browser. The previews represent the supplied source revision.
