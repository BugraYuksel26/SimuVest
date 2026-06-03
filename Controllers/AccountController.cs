using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimuVest.Data;
using SimuVest.Infrastructure;
using SimuVest.Models;
using SimuVest.ViewModels;

namespace SimuVest.Controllers;

public class AccountController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Login()
    {
        var model = new LoginViewModel
        {
            QuickAccounts = await GetQuickAccountsAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        model.QuickAccounts = await GetQuickAccountsAsync();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim().ToLowerInvariant();
        var user = await context.Users
            .FirstOrDefaultAsync(item => item.AktifMi && item.Email.ToLower() == email);

        if (user is null || user.SifreHash != model.Password)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya sifre hatali.");
            return View(model);
        }

        SessionUserContext.SignIn(HttpContext, user.KullaniciId);
        TempData["StatusMessage"] = $"{user.AdSoyad} hesabi acildi.";
        TempData["StatusTone"] = "success";
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickLogin(int userId)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.KullaniciId == userId && item.AktifMi);

        if (user is null)
        {
            TempData["StatusMessage"] = "Hizli giris hesabi bulunamadi.";
            TempData["StatusTone"] = "danger";
            return RedirectToAction(nameof(Login));
        }

        SessionUserContext.SignIn(HttpContext, user.KullaniciId);
        TempData["StatusMessage"] = $"{user.AdSoyad} hesabiyla devam ediliyor.";
        TempData["StatusTone"] = "success";
        return RedirectToAction("Index", "Dashboard");
    }

    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim().ToLowerInvariant();
        var exists = await context.Users.AnyAsync(item => item.Email.ToLower() == email);

        if (exists)
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta zaten kullaniliyor.");
            return View(model);
        }

        var user = new User
        {
            AdSoyad = model.FullName.Trim(),
            Email = email,
            SifreHash = model.Password,
            Rol = "Kullanici",
            SanalBakiye = 100000m,
            OlusturmaTarihi = DateTime.UtcNow,
            AktifMi = true
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        SessionUserContext.SignIn(HttpContext, user.KullaniciId);
        TempData["StatusMessage"] = "Yeni hesap olusturuldu.";
        TempData["StatusTone"] = "success";
        return RedirectToAction("Index", "Dashboard");
    }

    public async Task<IActionResult> Profile()
    {
        var user = await SessionUserContext.ResolveCurrentUserAsync(context, HttpContext, allowAutoSignIn: true, HttpContext.RequestAborted);

        if (user is null)
        {
            return RedirectToAction(nameof(Login));
        }

        var model = new ProfileViewModel
        {
            UserId = user.KullaniciId,
            FullName = user.AdSoyad,
            Email = user.Email,
            Role = user.Rol,
            Balance = user.SanalBakiye,
            CreatedAt = user.OlusturmaTarihi,
            PortfolioCount = await context.PortfolioItems.CountAsync(item => item.KullaniciId == user.KullaniciId),
            WatchlistCount = await context.WatchlistItems.CountAsync(item => item.KullaniciId == user.KullaniciId)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        var user = await SessionUserContext.ResolveCurrentUserAsync(context, HttpContext, allowAutoSignIn: true, HttpContext.RequestAborted);

        if (user is null)
        {
            return RedirectToAction(nameof(Login));
        }

        if (!ModelState.IsValid)
        {
            model.Role = user.Rol;
            model.Balance = user.SanalBakiye;
            model.CreatedAt = user.OlusturmaTarihi;
            model.PortfolioCount = await context.PortfolioItems.CountAsync(item => item.KullaniciId == user.KullaniciId);
            model.WatchlistCount = await context.WatchlistItems.CountAsync(item => item.KullaniciId == user.KullaniciId);
            return View(model);
        }

        var email = model.Email.Trim().ToLowerInvariant();
        var duplicate = await context.Users.AnyAsync(item => item.KullaniciId != user.KullaniciId && item.Email.ToLower() == email);

        if (duplicate)
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta baska bir hesapta kayitli.");
            model.Role = user.Rol;
            model.Balance = user.SanalBakiye;
            model.CreatedAt = user.OlusturmaTarihi;
            model.PortfolioCount = await context.PortfolioItems.CountAsync(item => item.KullaniciId == user.KullaniciId);
            model.WatchlistCount = await context.WatchlistItems.CountAsync(item => item.KullaniciId == user.KullaniciId);
            return View(model);
        }

        user.AdSoyad = model.FullName.Trim();
        user.Email = email;
        await context.SaveChangesAsync();

        TempData["StatusMessage"] = "Profil bilgileri guncellendi.";
        TempData["StatusTone"] = "success";
        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        SessionUserContext.SignOut(HttpContext);
        TempData["StatusMessage"] = "Oturum kapatildi.";
        TempData["StatusTone"] = "success";
        return RedirectToAction("Index", "Home");
    }

    private Task<List<QuickAccountViewModel>> GetQuickAccountsAsync()
    {
        return context.Users
            .AsNoTracking()
            .Where(item => item.AktifMi)
            .OrderBy(item => item.Rol)
            .ThenBy(item => item.AdSoyad)
            .Select(item => new QuickAccountViewModel(item.KullaniciId, item.AdSoyad, item.Email, item.Rol, item.SanalBakiye))
            .ToListAsync();
    }
}