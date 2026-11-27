namespace Example;
public interface IPriceRule
{
    decimal Price(decimal amount);
}

public class StandardPrice : IPriceRule
{
    public decimal Price(decimal amount) => amount;
}

public class MemberPrice : IPriceRule
{
    public decimal Price(decimal amount) => amount * .8m;
}
