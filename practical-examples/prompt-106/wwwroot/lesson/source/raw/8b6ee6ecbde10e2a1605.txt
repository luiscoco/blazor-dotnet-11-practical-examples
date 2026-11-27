using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration : IAsyncValidatableObject
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext context) => throw new InvalidOperationException("This model requires async validation.");
    public async IAsyncEnumerable<ValidationResult> ValidateAsync(ValidationContext context, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken token = default)
    {
        var directory = (AttendeeDirectory)context.GetService(typeof(AttendeeDirectory))!;
        if (await directory.Exists(Email, token))
            yield return new("Email is already registered.", [nameof(Email)]);
    }
}
