using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration
{
    public string Name { get; set; } = "";
    public int Seats { get; set; } = 1;
}
