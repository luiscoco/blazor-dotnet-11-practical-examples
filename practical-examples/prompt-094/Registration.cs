using System.ComponentModel.DataAnnotations;

namespace Example;
public class Registration
{
    [Range(1, 12)]
    public int Quantity { get; set; } = 1;

    [Range(0.01, 10000)]
    public decimal Price { get; set; } = 39m;
    public decimal Total => Quantity * Price;
}
