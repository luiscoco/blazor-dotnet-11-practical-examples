using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration
{
    [Required, RegularExpression("^[a-z0-9_]{3,20}$")]
    public string UserName { get; set; } = "";
}

public record UserNameStatus(bool Available);
