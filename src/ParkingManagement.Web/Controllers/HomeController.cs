using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ParkingManagement.Web.Controllers;

public class HomeController : Controller
{
    [Route("Home/Error")]
    public IActionResult Error()
    {
        ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View();
    }
}
