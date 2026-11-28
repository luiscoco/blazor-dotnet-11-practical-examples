# Verification scope

The source collection was checked locally with .NET SDK 11.0.100 before preparing this public student repository.

- 280 root applications and 9 supporting projects built.
- 50 component/service tests and 2 Playwright/axe-core cases passed in the code-colour review.
- 18 isolated browser reviews checked syntax colours, wrapping, source search and file/download fidelity.
- 1,269 displayed excerpts matched source; 5,532 full-file views had source-text preservation checks.
- The AOT example published with its code-view assets.
- All apps use the stacked exercise/guide layout. Prompt 5's desktop/mobile layout and default Client/Booking.razor panel were checked separately.

The student publication replaces the instructor-specific Azure resource/deployment with placeholders and uses a portable launcher. Private credentials, local SDKs, build caches, databases and detailed machine logs are excluded.

This is a dated local verification record, not a guarantee for every machine or provider. Cloud deployment, native device dialogs, SMTP delivery, external sign-in and every browser/platform combination were not exercised. See each lesson's prerequisites.

No hosted CI result is claimed for the initial publication.

## Recording verification update — 28 November 2026

The recording work exercised real registration and confirmation emails in an owned SMTP testing inbox, password reset, authenticator-code sign-in, virtual WebAuthn passkeys, and Microsoft Entra external sign-in. Passkeys used a browser test authenticator; no physical security-key demonstration is claimed.

All ten PWA examples were published and checked with browser networking offline. The synchronization examples additionally used their SQLite-backed APIs, including a real two-client version conflict and explicit resolution. The Docker app, Redis cache, Aspire frontend/backend orchestration, and real Azure OpenAI examples were exercised separately. The included component and browser test projects were rerun during recording.

Cloud-hosting recordings and the native file-picker upload remain pending. This repository contains source and infographic assets; private recording profiles, demo databases, SMTP inbox credentials, and instructor provider keys are excluded.

## Public student copy — 27 November 2026

Prompts 001 (server), 005 (hosted WebAssembly) and 261 (Azure OpenAI integration) were rebuilt from the prepared public copy with .NET SDK 11.0.100. All three builds passed with zero warnings and errors. The AI check compiled the integration; it did not call a paid provider.
