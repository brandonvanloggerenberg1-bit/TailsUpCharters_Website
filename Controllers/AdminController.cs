using Microsoft.AspNetCore.Mvc;

public class AdminController : Controller
{
    private readonly BookingService _bookingService;

    public AdminController(BookingService bookingService)
    {
        _bookingService = bookingService;
    }

    public IActionResult Bookings()
    {
        var bookings = _bookingService.GetBookings();
        return View(bookings);
    }
}
