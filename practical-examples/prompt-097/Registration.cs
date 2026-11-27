using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration
{
    [Range(typeof(bool), "true", "true", ErrorMessage = "Confirm the demo data before submitting.")]
    public bool Confirmed { get; set; }
}
