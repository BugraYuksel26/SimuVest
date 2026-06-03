using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimuVest.Data;
using SimuVest.Infrastructure;
using SimuVest.ViewModels;

namespace SimuVest.Controllers;

public class TransactionsController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index(string? type)
    {
        var user = await SessionUserContext.ResolveCurrentUserAsync(context, HttpContext, allowAutoSignIn: true, HttpContext.RequestAborted);

        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var query = context.Transactions
            .AsNoTracking()
            .Include(item => item.Stock)
            .Where(item => item.KullaniciId == user.KullaniciId);

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(item => item.IslemTuru == type.Trim());
        }

        var items = await query
            .OrderByDescending(item => item.IslemTarihi)
            .Select(item => new TransactionRowViewModel(
                item.Stock != null ? item.Stock.HisseKodu : "-",
                item.Stock != null ? item.Stock.HisseAdi : "Silinmis hisse",
                item.IslemTuru,
                item.Adet,
                item.IslemFiyati,
                item.ToplamTutar,
                item.IslemTarihi))
            .ToListAsync();

        var model = new TransactionsPageViewModel
        {
            UserName = user.AdSoyad,
            Filter = type?.Trim() ?? string.Empty,
            Items = items
        };

        return View(model);
    }
}