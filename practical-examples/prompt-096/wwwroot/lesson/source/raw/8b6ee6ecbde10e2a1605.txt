using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration
{
    [Required]
    public string Track { get; set; } = "";
}
