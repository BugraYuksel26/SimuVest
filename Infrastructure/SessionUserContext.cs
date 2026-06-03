using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SimuVest.Data;
using SimuVest.Models;

namespace SimuVest.Infrastructure;

public static class SessionUserContext
{
    public const string CurrentUserSessionKey = "SimuVest.CurrentUserId";

    public static int? GetCurrentUserId(HttpContext httpContext)
    {
        return httpContext.Session.GetInt32(CurrentUserSessionKey);
    }

    public static void SignIn(HttpContext httpContext, int userId)
    {
        httpContext.Session.SetInt32(CurrentUserSessionKey, userId);
    }

    public static void SignOut(HttpContext httpContext)
    {
        httpContext.Session.Remove(CurrentUserSessionKey);
    }

    public static async Task<User?> ResolveCurrentUserAsync(
        AppDbContext context,
        HttpContext httpContext,
        bool allowAutoSignIn = true,
        CancellationToken cancellationToken = default)
    {
        var currentUserId = GetCurrentUserId(httpContext);

        if (currentUserId.HasValue)
        {
            var signedInUser = await context.Users
                .FirstOrDefaultAsync(user => user.KullaniciId == currentUserId.Value && user.AktifMi, cancellationToken);

            if (signedInUser is not null)
            {
                return signedInUser;
            }
        }

        if (!allowAutoSignIn)
        {
            return null;
        }

        var defaultUser = await context.Users
            .Where(user => user.AktifMi && user.Rol == "Kullanici")
            .OrderBy(user => user.KullaniciId)
            .FirstOrDefaultAsync(cancellationToken)
            ?? await context.Users
                .Where(user => user.AktifMi)
                .OrderBy(user => user.KullaniciId)
                .FirstOrDefaultAsync(cancellationToken);

        if (defaultUser is not null)
        {
            SignIn(httpContext, defaultUser.KullaniciId);
        }

        return defaultUser;
    }
}