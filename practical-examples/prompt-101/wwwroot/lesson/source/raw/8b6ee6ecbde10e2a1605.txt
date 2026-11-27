using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration
{
    [Required, StringLength(60)]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Range(1, 12)]
    public int Seats { get; set; } = 1;
}
