using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission06_Jeon.Models;

namespace Mission06_Jeon.Controllers;

// Controller for general site pages such as Home and Get to Know Joel

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult GetToKnowJoel()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}