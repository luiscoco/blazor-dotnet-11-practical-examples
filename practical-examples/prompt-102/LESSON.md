# Display validation errors using ValidationMessage and ValidationSummary

DataAnnotationsValidator connects model attributes to EditContext. Field messages and the summary render the resulting validation state.

1. **Submit empty or invalid fields** The declared Required, EmailAddress and Range rules reject the model.
2. **Correct the fields and submit** Field errors clear and the valid-submit callback runs.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
