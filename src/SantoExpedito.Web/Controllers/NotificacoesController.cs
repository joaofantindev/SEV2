using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SantoExpedito.Application.Services;

namespace SantoExpedito.Web.Controllers;

[Authorize]
public sealed class NotificacoesController : Controller
{
    private readonly NotificationService _notifications;

    public NotificacoesController(NotificationService notifications)
    {
        _notifications = notifications;
    }

    [HttpGet]
    public async Task<IActionResult> Summary()
    {
        var userKey = User.Identity?.Name ?? "system";
        var summary = await _notifications.GetSummaryAsync(userKey, HttpContext.RequestAborted);
        return Json(summary);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear()
    {
        var userKey = User.Identity?.Name ?? "system";
        await _notifications.ClearAsync(userKey, User.Identity?.Name, HttpContext.RequestAborted);
        return Ok(new { ok = true });
    }
}
