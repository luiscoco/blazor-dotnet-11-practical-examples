using System.ComponentModel.DataAnnotations;

namespace Example;
public sealed class CompanyEmailAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is string email && email.EndsWith("@example.com", StringComparison.OrdinalIgnoreCase);
    public CompanyEmailAttribute()
    {
        ErrorMessage = "Use an @example.com training email.";
    }
}
