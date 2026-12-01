using Microsoft.AspNetCore.Mvc;
using SantoExpedito.Web.Models;
using System.Diagnostics;

namespace SantoExpedito.Web.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Dashboard";
        ViewData["ActivePage"] = "dashboard";
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
