using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration
{
    [Range(1, 12)]
    public int Seats { get; set; } = 1;
}
