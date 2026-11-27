# Manage form state using EditContext

EditContext is the form-state object. Its state and notifications are observable independently of the model.

1. **Edit and leave a field** EditContext records modification and the changed field name.
2. **Mark unmodified** The dirty state clears while model values remain.
3. **Submit an empty required name** Validation fails through the same EditContext.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
