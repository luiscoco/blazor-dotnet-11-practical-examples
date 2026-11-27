# Implement field-level validation using EditContext

Field-level validation uses EditContext notifications and a ValidationMessageStore rather than a model attribute.

1. **Enter more than 20 characters and leave the field** The OnFieldChanged handler adds a message to that field.
2. **Shorten the text and leave the field** ValidationMessageStore clears the previous message and the error count becomes zero.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
