using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DOAN_CLOUND.Models
{
    public static class SessionHelper
    {
        public const string UserId = "taikhoan";
        public const string Role = "vaitro";
        public const string UserName = "tendn";
        private const string Cart = "GioHang";

        public static List<GioHang> LayGioHang(this ISession session)
        {
            var json = session.GetString(Cart);
            return json == null ? new List<GioHang>() : JsonSerializer.Deserialize<List<GioHang>>(json);
        }

        public static void LuuGioHang(this ISession session, List<GioHang> cart)
        {
            if (cart == null || cart.Count == 0) session.Remove(Cart);
            else session.SetString(Cart, JsonSerializer.Serialize(cart));
        }
    }

    /// <summary>
    /// Trang quản lý chỉ dành cho ADMIN. Bản gốc chỉ kiểm tra ở trang Index_Products,
    /// các trang thêm, sửa, xoá còn lại ai cũng mở được.
    /// </summary>
    public class AdminOnlyAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.HttpContext.Session.GetString(SessionHelper.Role) != "ADMIN")
                context.Result = new RedirectToActionResult("DangNhap", "Home", null);
        }
    }
}
