using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration
{
    [Required]
    public string Name { get; set; } = "";
    public string Notes { get; set; } = "";
}
