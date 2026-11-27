using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration
{
    [Required, EmailAddress, CompanyEmail]
    public string Email { get; set; } = "";
}
