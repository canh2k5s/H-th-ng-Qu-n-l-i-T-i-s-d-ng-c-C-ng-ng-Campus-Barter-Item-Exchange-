using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CampusBarter.Filters;

public class PhanQuyenAttribute : ActionFilterAttribute
{
    private readonly int _vaiTroYeuCau;

    public PhanQuyenAttribute(int vaiTroYeuCau = 0)
    {
        _vaiTroYeuCau = vaiTroYeuCau;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var userId = context.HttpContext.Session.GetInt32("UserId");
        var vaiTroId = context.HttpContext.Session.GetInt32("VaiTroId");

        if (userId == null || vaiTroId == null)
        {
            context.Result = new RedirectToActionResult("DangNhap", "TaiKhoan", null);
            return;
        }

        if (_vaiTroYeuCau != 0 && vaiTroId != _vaiTroYeuCau)
        {
            if (vaiTroId == 1)
            {
                context.Result = new RedirectToActionResult("Index", "Admin", null);
            }
            else
            {
                context.Result = new RedirectToActionResult("Index", "MonDo", null);
            }
            return;
        }

        base.OnActionExecuting(context);
    }
}