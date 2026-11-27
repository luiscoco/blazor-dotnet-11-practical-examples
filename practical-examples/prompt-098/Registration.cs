using System.ComponentModel.DataAnnotations;

namespace Example;
public enum DeliveryMode
{
    Onsite,
    Online
}

public class Registration
{
    public DeliveryMode Delivery { get; set; } = DeliveryMode.Onsite;
    public decimal Price => Delivery == DeliveryMode.Onsite ? 39m : 29m;
}
