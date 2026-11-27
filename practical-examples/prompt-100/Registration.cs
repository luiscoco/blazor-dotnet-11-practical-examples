using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration
{
    [Required]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string Track { get; set; } = "";
}
