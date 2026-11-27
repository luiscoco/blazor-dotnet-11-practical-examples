using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration : IValidatableObject
{
    public DateOnly Start { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly End { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
    public int Days => End.DayNumber - Start.DayNumber + 1;

    public IEnumerable<ValidationResult> Validate(ValidationContext c)
    {
        if (End < Start)
            yield return new("End must not precede start.", [nameof(End)]);
    }
}
