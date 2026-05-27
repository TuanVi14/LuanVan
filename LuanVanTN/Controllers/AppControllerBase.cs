using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace QuanLyTaiChinhCaNhan.Controllers;

public abstract class AppControllerBase : Controller
{
    protected int GetCurrentUserId()
    {
        var claimValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(claimValue, out var userId))
        {
            return userId;
        }

        // TODO: remove this fallback after enforcing authentication on every module.
        return 1;
    }
}
