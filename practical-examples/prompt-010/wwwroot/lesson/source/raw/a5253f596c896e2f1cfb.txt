namespace Contracts;
public sealed class BookingService
{
    public int Remaining { get; private set; } = 12;

    public bool Book()
    {
        if (Remaining == 0)
            return false;
        Remaining--;
        return true;
    }
}
