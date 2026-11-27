# Student setup and troubleshooting

1. Install the .NET 11 SDK and confirm dotnet --list-sdks.
2. Clone the repository and open one application folder.
3. Read its README, restore packages and run dotnet run.
4. Open the port listed in that README or terminal output.
5. Follow the actions and expected results before changing code.

## Common issues

- **SDK not found:** install a compatible .NET 11 SDK. Projects select 11.0.100 with feature-band roll-forward within .NET 11.
- **Missing workload:** install the workload documented by the lesson. AOT uses wasm-tools; native apps need platform tooling.
- **Port busy:** stop your other instance with Ctrl+C, or choose an unused server URL.
- **Provider missing:** follow PROVIDERS.md and the app README. Instructor credentials are not supplied.
- **Email confirmation:** configure real SMTP and use the confirmation email. No bypass is provided.
- **Old styling:** stop/restart the app and refresh the browser.
- **Old PWA content:** update or unregister this local example's service worker through browser application tools.
- **Browser tests:** install the Playwright browser matching the test package and set EXAMPLE_BASE_URL as documented.

Use prompt 001 for a minimal first run. Advanced cloud and native examples have additional prerequisites.
