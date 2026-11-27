namespace Example;
public record Quote(int Seats, decimal UnitPrice, decimal Total);
public sealed class QuoteService
{
    public Quote Calculate(int seats)
    {
        if (seats < 1 || seats > 12)
            throw new ArgumentOutOfRangeException(nameof(seats));
        const decimal trustedPrice = 39m;
        return new(seats, trustedPrice, seats * trustedPrice);
    }
}
