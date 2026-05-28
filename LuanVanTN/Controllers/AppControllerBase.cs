using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace QuanLyTaiChinhCaNhan.Controllers;

[Authorize]
public abstract class AppControllerBase : Controller
{
    protected int GetCurrentUserId()
    {
        var claimValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(claimValue, out var userId))
        {
            return userId;
        }

        throw new UnauthorizedAccessException("Khong tim thay thong tin nguoi dung dang nhap.");
    }
}
