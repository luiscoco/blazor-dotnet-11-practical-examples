using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration
{
    [Display(Name = "Workshop delivery date")]
    public DateTime ProductionDate { get; set; } = DateTime.Today;

    [Required, EmailAddress, Display(Name = "Primary contact email")]
    public string Email { get; set; } = "";
}
