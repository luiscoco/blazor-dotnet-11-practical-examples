# Access device location with permission handling

Request foreground location permission in context before reading location. A permitted request can still fail or return no position.

1. **Native location permission** Request location and observe the actual permission or location result.
2. **Read the host and service implementation** The Razor UI calls the platform implementation through DI.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
