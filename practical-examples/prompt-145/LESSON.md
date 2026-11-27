# Handle HTTP failures using Problem Details responses

Problem Details supplies a structured error shape instead of forcing the UI to parse arbitrary error strings. The status code still determines success or failure.

1. **GET products** See the actual JSON body and HTTP 200 response.
2. **Change the request input and invoke the operation** The status, method, elapsed time, and data reflect the actual HTTP request.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
