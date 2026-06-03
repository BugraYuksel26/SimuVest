using Microsoft.AspNetCore.Mvc;
using SimuVest.Data;
using SimuVest.Infrastructure;
using SimuVest.Models;
using SimuVest.ViewModels;

namespace SimuVest.Controllers;

public class ContactController(AppDbContext context) : Controller
{
    private const string WhatsAppNumber = "05070666208";

    public async Task<IActionResult> Index()
    {
        var currentUser = await SessionUserContext.ResolveCurrentUserAsync(context, HttpContext, allowAutoSignIn: false, HttpContext.RequestAborted);

        var model = new ContactPageViewModel
        {
            AdSoyad = currentUser?.AdSoyad ?? string.Empty,
            Email = currentUser?.Email ?? string.Empty,
            WhatsAppNumber = WhatsAppNumber
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactPageViewModel model)
    {
        model.WhatsAppNumber = WhatsAppNumber;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        context.ContactMessages.Add(new ContactMessage
        {
            AdSoyad = model.AdSoyad.Trim(),
            Email = model.Email.Trim(),
            Konu = model.Konu.Trim(),
            Mesaj = model.Mesaj.Trim(),
            GonderimTarihi = DateTime.UtcNow,
            OkunduMu = false
        });

        await context.SaveChangesAsync();

        TempData["StatusMessage"] = "Mesajin kaydedildi. Istersen ayni anda WhatsApp hattina da yazabilirsin.";
        TempData["StatusTone"] = "success";
        return RedirectToAction(nameof(Index));
    }
}