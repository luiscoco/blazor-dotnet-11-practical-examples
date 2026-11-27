# Bind static SSR forms with [SupplyParameterFromForm] and FormName

A static SSR form posts over HTTP. FormName selects the handler and SupplyParameterFromForm repopulates the server model.

1. **Submit a valid name and email** A POST maps the named form into a new server component instance.
2. **Reload the GET page** The submitted state is not automatically durable storage; the new request starts with a fresh model.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
