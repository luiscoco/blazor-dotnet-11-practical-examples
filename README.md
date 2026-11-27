# Blazor .NET 11 Masterclass — 280 Practical Applications

![Blazor .NET 11: 280 practical applications](docs/assets/course-banner.svg)

**Learn modern Blazor by running focused examples, exploring the component code, and connecting each concept to a working application.**

This public student repository contains **280 independent applications across 28 modules**, created by **[Luis Coco Enríquez](https://github.com/luiscoco)**. Follow a path from Razor fundamentals to data-driven apps, secure accounts, real-time experiences, Hybrid applications, cloud hosting and real Azure OpenAI integration.

> **The Udemy course is coming soon.**
> Prefer a guided path through these examples? **Watch this repository for the published course link and launch updates.** Explore and run the code today.
>
> [Explore all 280 lessons](docs/CURRICULUM.md) · [Run your first app](#quick-start) · [Course updates](COURSE.md)

## What makes these examples useful?

- **One concept at a time.** Each prompt has its own app folder, setup instructions, actions and expected results.
- **See the idea and implementation together.** Every app includes its infographic and a syntax-coloured code reference.
- **Start with the component.** The lesson's Razor code opens first; startup and supporting files remain available.
- **Read complete files.** Source browsers provide search, wrapping, copying and downloads.
- **Use real integrations.** AI lessons target your Azure OpenAI deployment; data, identity and cloud examples document their actual prerequisites.
- **Build toward a larger app.** Prompt 280 combines Identity, EF Core, QuickGrid, multiple render modes, SignalR, AI assistance, tests and container packaging.

The code is available now. The upcoming course will be linked here when published.

## Quick start

Install a compatible **.NET 11 SDK**. The apps pin SDK 11.0.100 with feature-band roll-forward within .NET 11. Extra workloads are needed only for the lessons that use them.

~~~bash
git clone https://github.com/luiscoco/blazor-dotnet-11-practical-examples.git
cd blazor-dotnet-11-practical-examples
cd practical-examples/prompt-001
dotnet run
~~~

Open **http://localhost:5101**, then select **Verify my .NET environment**.

**Using PowerShell from the repository root?**

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File practical-examples/Run-Example.ps1 -Number 5
~~~

Open **http://localhost:5105** for prompt 5. Change the number to choose another application. Run one app at a time when starting out; stop it with **Ctrl+C**.

On macOS or Linux, run the same server/browser examples with dotnet run from the selected folder. Windows native lessons need their documented platform and workload.

## Choose your starting point

| Your goal | Start here |
| --- | --- |
| Verify your environment | [001 — SDK verification](practical-examples/prompt-001/README.md) |
| Understand browser execution | [005 — Interactive WebAssembly](practical-examples/prompt-005/README.md) |
| Learn forms and validation | [091 — EditForm](practical-examples/prompt-091/README.md) |
| See a real database conflict | [156 — Optimistic concurrency](practical-examples/prompt-156/README.md) |
| Protect an account workflow | [171 — ASP.NET Core Identity](practical-examples/prompt-171/README.md) |
| Add real-time communication | [191 — SignalR chat](practical-examples/prompt-191/README.md) |
| Explore offline browser apps | [231 — Standalone PWA](practical-examples/prompt-231/README.md) |
| Build a Hybrid app | [241 — MAUI Blazor Hybrid](practical-examples/prompt-241/README.md) |
| Stream an AI response | [261 — IChatClient and Azure OpenAI](practical-examples/prompt-261/README.md) |
| Combine the course concepts | [280 — SaaS-style capstone](practical-examples/prompt-280/README.md) |

## The learning path

**Foundations → interactive components → data and security → richer experiences → deployment and AI**

- **Blazor foundations:** project structure, render modes, components, parameters, events, layouts, lifecycle and routing.
- **Application development:** forms, validation, DI, browser APIs, HTTP, EF Core and QuickGrid.
- **Secure and connected experiences:** Identity, authorization, SignalR, testing, accessibility and localization.
- **Beyond the browser:** PWAs, offline sync, MAUI Hybrid, WPF and Windows Forms.
- **Hosting and AI:** containers, Azure, Redis, OpenTelemetry, Aspire, streaming chat, agent tools, approvals, RAG and AG-UI.

[Browse the complete 28-module curriculum →](docs/CURRICULUM.md)

## See the lesson format

The practical exercise appears first. Its concept guide, infographic and coloured source panels follow below it.

![Interactive WebAssembly lesson infographic](practical-examples/prompt-005/wwwroot/lesson/infographic.png)

Each folder includes a source browser at wwwroot/lesson/source/index.html. Open it directly to read code without starting a server. Open [the collection catalog](practical-examples/index.html) locally after cloning for searchable browsing.

## Requirements and real services

Introductory server/browser lessons need the .NET 11 SDK and package restore access. Advanced examples may additionally require:

| Examples | Additional setup |
| --- | --- |
| SQL Server / Redis | Your own configured service connection |
| Identity email workflows | A real SMTP provider |
| External sign-in | Your Entra ID / OIDC application |
| WebAssembly AOT | The wasm-tools workload |
| Native and Hybrid apps | Platform SDK/workload and supported OS |
| Cloud deployment | Your own subscription, resources and credentials |
| AI and agents | Your Azure OpenAI endpoint, deployment and server-side key |

Read the selected README before running an advanced example. Some .NET 11 AI packages are experimental and pinned. See [provider setup](docs/PROVIDERS.md), [API references](practical-examples/SOURCES.md) and [troubleshooting](docs/GETTING-STARTED.md).

Credentials, databases, local SDKs and build outputs are excluded. Checked-in provider values are placeholders.

## Who is this for?

C# developers who want to understand Blazor through practical examples, developers moving into interactive .NET applications, and students seeking a structured route through modern .NET UI development.

Basic C# knowledge helps. Work through the numbered lessons or use the repository as a concept reference.

## Course launch

The Udemy course has **not been published yet**. There is no enrollment or coupon link at this stage.

**Watch this repository for launch updates**, and [follow Luis on GitHub](https://github.com/luiscoco) for related learning projects. The verified course link will be added here and to [COURSE.md](COURSE.md) when available.

If the examples help you, a GitHub star makes the project easier for other learners to discover.

## Getting help

Open an issue with the **prompt number**, your **OS**, dotnet --info, the command you ran and the relevant error. Remove credentials and personal data from logs.

Read the [verification scope](docs/VALIDATION.md) for what was tested. These are teaching examples; advanced services and native permissions need their documented setup.

Third-party components retain their licenses and notices; see [third-party notes](docs/THIRD-PARTY.md).
