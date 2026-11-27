# Mock HTTP dependencies in component tests

Replace the HTTP transport in test DI so the component receives deterministic data without network calls.

1. **Run the HTTP dependency tests** The isolated test supplies a controlled HTTP dependency; the app itself uses its real API.
2. **Open the test snippets and run the command** The assertions are part of this independent application.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
