using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration : IValidatableObject
{
    [Required, MinLength(8)]
    public string Password { get; set; } = "";

    [Required]
    public string Confirm { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext c)
    {
        if (Password != Confirm)
            yield return new("The two values must match.", [nameof(Confirm)]);
    }
}
