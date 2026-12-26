using System.Text.RegularExpressions;
using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace DOAN_CLOUND.Controllers
{
    /// <summary>Đặt bàn: khách gửi yêu cầu, quản lý xác nhận hoặc huỷ.</summary>
    public class BookingController(WebCafeDataContext db, Lang lang) : Controller
    {
        // Giờ mở cửa ghi trên trang chủ: thứ Hai đến thứ Sáu, 8:00 đến 21:00
        private static readonly TimeOnly Open = new(8, 0), Close = new(21, 0);
        private const int MaxDays = 60, MaxGuests = 20;

        /// <summary>Form gửi bằng JavaScript, trả về JSON để khách không mất những gì đã nhập.</summary>
        [HttpPost, EnableRateLimiting("form")]
        public ActionResult Create(string name, string phone, DateOnly? date, TimeOnly? time, int? guests, string note)
        {
            name = name?.Trim();
            phone = phone?.Trim();
            note = note?.Trim();
            var now = VnTime.Now;
            string loi = null;
            if (string.IsNullOrEmpty(name)) loi = lang["Vui lòng nhập họ tên."];
            else if (name.Length > 100 || note?.Length > 500) loi = lang["Thông tin nhập quá dài."];
            else if (phone == null || !Regex.IsMatch(phone, @"^[0-9+ ().-]{8,20}$") || phone.Count(char.IsAsciiDigit) < 8) loi = lang["Số điện thoại không hợp lệ."];
            else if (date == null || time == null) loi = lang["Vui lòng chọn ngày và giờ."];
            else if (guests is null or < 1 or > MaxGuests) loi = lang["Số khách phải từ 1 đến 20."];
            else if (date.Value.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || time < Open || time >= Close)
                loi = lang["Quán mở cửa thứ Hai đến thứ Sáu, từ 8:00 đến 21:00. Bạn chọn giờ khác nhé."];
            else if (date.Value.ToDateTime(time.Value) <= now) loi = lang["Giờ này đã qua. Bạn chọn giờ khác nhé."];
            else if (date > DateOnly.FromDateTime(now).AddDays(MaxDays)) loi = lang["Chỉ nhận đặt bàn trước tối đa 60 ngày."];
            if (loi != null) return Json(new { success = false, message = loi });

            db.BOOKINGs.Add(new BOOKING
            {
                HOTEN = name, SODT = phone, GHICHU = string.IsNullOrEmpty(note) ? null : note, SOKHACH = guests.Value,
                THOIGIAN = date.Value.ToDateTime(time.Value), MAKH = CustomerId(), NGAYTAO = now
            });
            db.SaveChanges();
            return Json(new { success = true, message = lang["Đã nhận yêu cầu đặt bàn. Đây là web demo nên bàn sẽ không được giữ thật."] });
        }

        /// <summary>Khách tự huỷ, chỉ huỷ được bàn của mình và chưa tới giờ.</summary>
        [HttpPost]
        public ActionResult Cancel(int id)
        {
            var customer = CustomerId();
            if (customer == null) return RedirectToAction("DangNhap", "Home", new { returnUrl = "/Home/LichSu" });
            var now = VnTime.Now;
            var ok = db.BOOKINGs.Where(b => b.ID == id && b.MAKH == customer && b.TRANGTHAI != 2 && b.THOIGIAN > now)
                .ExecuteUpdate(s => s.SetProperty(b => b.TRANGTHAI, 2)) == 1;
            TempData["ThongBao"] = lang[ok ? "Đã huỷ đặt bàn." : "Không huỷ được đặt bàn này."];
            return RedirectToAction("LichSu", "Home", null, "dat-ban");
        }

        // ===== Trang quản lý =====
        [AdminOnly]
        public ActionResult Index() => View(db.BOOKINGs.AsNoTracking().OrderByDescending(b => b.THOIGIAN).ToList());

        /// <summary>Xác nhận (1) hoặc huỷ (2). Bàn đã huỷ thì không mở lại.</summary>
        [AdminOnly, HttpPost]
        public ActionResult SetStatus(int id, int status)
        {
            if (status is not (1 or 2)) return BadRequest();
            db.BOOKINGs.Where(b => b.ID == id && b.TRANGTHAI < status).ExecuteUpdate(s => s.SetProperty(b => b.TRANGTHAI, status));
            return RedirectToAction("Index");
        }

        [AdminOnly, HttpPost]
        public ActionResult Delete(int id)
        {
            db.BOOKINGs.Where(b => b.ID == id).ExecuteDelete();
            return RedirectToAction("Index");
        }

        // Tài khoản có thể vừa bị quản lý xoá trong khi khách còn đăng nhập
        private int? CustomerId()
        {
            var id = HttpContext.Session.GetInt32(SessionHelper.UserId);
            return id != null && db.USERs.Any(u => u.ID == id) ? id : null;
        }
    }
}
