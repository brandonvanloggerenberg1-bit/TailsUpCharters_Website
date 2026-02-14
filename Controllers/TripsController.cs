using Microsoft.AspNetCore.Mvc;

public class TripsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
