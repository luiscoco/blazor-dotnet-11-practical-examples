using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration : IValidatableObject
{
    [Required, StringLength(60), Display(Name = "Full name")]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Range(1, 12)]
    public int Seats { get; set; } = 1;
    public string Notes { get; set; } = "";
    public DateTime Start { get; set; } = DateTime.Today;
    public DateTime End { get; set; } = DateTime.Today.AddDays(1);
    public string Track { get; set; } = "Razor";

    [Range(typeof(bool), "true", "true", ErrorMessage = "Accept the booking terms.")]
    public bool Accepted { get; set; }
    public string Delivery { get; set; } = "In person";

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (End < Start)
            yield return new("End must be on or after start.", [nameof(End)]);
    }
}
