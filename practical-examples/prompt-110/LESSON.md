# Implement server-side revalidation for untrusted form submissions

The server validates untrusted input and calculates consequential values from authoritative data. Client-submitted totals are not trusted.

1. **Submit 2 seats and an untrusted total of 0** The server calculates 78 using its own unit price.
2. **Submit 99 seats** Server validation rejects the request, even when browser validation is bypassed.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
