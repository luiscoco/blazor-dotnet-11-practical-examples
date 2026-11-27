using Contracts;

var bookings = new BookingService();
for (int i = 0; i < 12; i++)
    if (!bookings.Book())
        throw new Exception("Booking failed before capacity");
if (bookings.Book() || bookings.Remaining != 0)
    throw new Exception("Capacity exceeded");
Console.WriteLine("PASS: booking capacity enforced");
