using System.Text.Json;

public class BookingService
{
    private readonly string _filePath = "Data/bookings.json";

    public List<Booking> GetBookings()
    {
        if (!File.Exists(_filePath))
            return new List<Booking>();

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<Booking>>(json) ?? new List<Booking>();
    }

    public void SaveBooking(Booking booking)
    {
        var bookings = GetBookings();
        booking.Id = bookings.Count + 1;
        bookings.Add(booking);

        var json = JsonSerializer.Serialize(bookings, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(_filePath, json);
    }
}
