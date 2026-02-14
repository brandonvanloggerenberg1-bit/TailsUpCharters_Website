using Microsoft.AspNetCore.Mvc;

public class BookingController : Controller
{
    private readonly BookingService _bookingService;

    public BookingController(BookingService bookingService)
    {
        _bookingService = bookingService;
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Booking booking)
    {
        if (ModelState.IsValid)
        {
            _bookingService.SaveBooking(booking);
            return RedirectToAction("Success");
        }

        return View(booking);
    }

    public IActionResult Success()
    {
        return View();
    }
}

