using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcFriends.Models;

namespace MvcFriends.Controllers;

public class FundamentalsController : Controller
{
    public IActionResult AccessDeveloperOptions()
    {
        return View();
    }
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
