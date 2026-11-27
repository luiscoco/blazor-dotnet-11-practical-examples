using System.ComponentModel.DataAnnotations;

namespace Example;
public class BookingOptions
{
    [Required]
    public string Title { get; set; } = "";

    [Range(1, 100)]
    public int Capacity { get; set; }
}
