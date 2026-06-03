using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimuVest.Data;
using SimuVest.Infrastructure;
using SimuVest.ViewModels;

namespace SimuVest.Controllers;

public class AdminController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var admin = await GetSignedInAdminAsync();

        if (admin is null)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        var model = new AdminDashboardViewModel
        {
            AdminName = admin.AdSoyad,
            TotalUsers = await context.Users.CountAsync(),
            ActiveStocks = await context.Stocks.CountAsync(item => item.AktifMi),
            UnreadMessages = await context.ContactMessages.CountAsync(item => !item.OkunduMu),
            TotalVirtualBalance = await context.Users.Where(item => item.Rol == "Kullanici").SumAsync(item => item.SanalBakiye),
            Users = await context.Users
                .AsNoTracking()
                .OrderByDescending(item => item.OlusturmaTarihi)
                .Select(item => new AdminUserRowViewModel(item.KullaniciId, item.AdSoyad, item.Email, item.Rol, item.SanalBakiye, item.AktifMi, item.OlusturmaTarihi))
                .ToListAsync(),
            Stocks = await context.Stocks
                .AsNoTracking()
                .OrderBy(item => item.HisseKodu)
                .Select(item => new AdminStockRowViewModel(item.HisseId, item.HisseKodu, item.HisseAdi, item.GuncelFiyat, item.HaftalikDegisimOrani, item.IslemHacmi, item.AktifMi))
                .ToListAsync(),
            Messages = await context.ContactMessages
                .AsNoTracking()
                .OrderByDescending(item => item.GonderimTarihi)
                .Select(item => new AdminMessageRowViewModel(item.MesajId, item.AdSoyad, item.Email, item.Konu, item.Mesaj, item.GonderimTarihi, item.OkunduMu))
                .ToListAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUser(int id)
    {
        var admin = await GetSignedInAdminAsync();

        if (admin is null)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        var user = await context.Users.FirstOrDefaultAsync(item => item.KullaniciId == id);

        if (user is null)
        {
            TempData["StatusMessage"] = "Kullanici bulunamadi.";
            TempData["StatusTone"] = "danger";
            return RedirectToAction(nameof(Index));
        }

        if (user.KullaniciId == admin.KullaniciId)
        {
            TempData["StatusMessage"] = "Kendi yonetici hesabini pasife alamazsin.";
            TempData["StatusTone"] = "danger";
            return RedirectToAction(nameof(Index));
        }

        user.AktifMi = !user.AktifMi;
        await context.SaveChangesAsync();

        TempData["StatusMessage"] = $"{user.AdSoyad} durumu guncellendi.";
        TempData["StatusTone"] = "success";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStock(int id)
    {
        var admin = await GetSignedInAdminAsync();

        if (admin is null)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        var stock = await context.Stocks.FirstOrDefaultAsync(item => item.HisseId == id);

        if (stock is null)
        {
            TempData["StatusMessage"] = "Hisse bulunamadi.";
            TempData["StatusTone"] = "danger";
            return RedirectToAction(nameof(Index));
        }

        stock.AktifMi = !stock.AktifMi;
        await context.SaveChangesAsync();

        TempData["StatusMessage"] = $"{stock.HisseKodu} durumu guncellendi.";
        TempData["StatusTone"] = "success";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleMessage(int id)
    {
        var admin = await GetSignedInAdminAsync();

        if (admin is null)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        var message = await context.ContactMessages.FirstOrDefaultAsync(item => item.MesajId == id);

        if (message is null)
        {
            TempData["StatusMessage"] = "Mesaj bulunamadi.";
            TempData["StatusTone"] = "danger";
            return RedirectToAction(nameof(Index));
        }

        message.OkunduMu = !message.OkunduMu;
        await context.SaveChangesAsync();

        TempData["StatusMessage"] = $"{message.AdSoyad} mesaj durumu guncellendi.";
        TempData["StatusTone"] = "success";
        return RedirectToAction(nameof(Index));
    }

    private async Task<Models.User?> GetSignedInAdminAsync()
    {
        var currentUser = await SessionUserContext.ResolveCurrentUserAsync(context, HttpContext, allowAutoSignIn: false, HttpContext.RequestAborted);

        if (currentUser is null || currentUser.Rol != "Yonetici" || !currentUser.AktifMi)
        {
            TempData["StatusMessage"] = "Bu alan yalnizca yonetici hesabinda acilir.";
            TempData["StatusTone"] = "danger";
            return null;
        }

        return currentUser;
    }
}