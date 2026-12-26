using System.Text.RegularExpressions;
using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace DOAN_CLOUND.Controllers
{
    /// <summary>Lời nhắn từ trang liên hệ, quản lý đọc trong trang quản lý.</summary>
    public class ContactController(WebCafeDataContext db, Lang lang) : Controller
    {
        [HttpPost, EnableRateLimiting("form")]
        public ActionResult Create(string name, string email, string subject, string message)
        {
            name = name?.Trim();
            email = email?.Trim();
            subject = subject?.Trim();
            message = message?.Trim();
            string loi = null;
            if (string.IsNullOrEmpty(name)) loi = lang["Vui lòng nhập họ tên."];
            else if (string.IsNullOrEmpty(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) loi = lang["Email không hợp lệ."];
            else if (string.IsNullOrEmpty(message)) loi = lang["Vui lòng nhập lời nhắn."];
            else if (name.Length > 100 || email.Length > 100 || subject?.Length > 200 || message.Length > 2000) loi = lang["Thông tin nhập quá dài."];
            if (loi != null) return Json(new { success = false, message = loi });

            db.CONTACTs.Add(new CONTACT
            {
                HOTEN = name, EMAIL = email, TIEUDE = string.IsNullOrEmpty(subject) ? null : subject, NOIDUNG = message, NGAYGUI = VnTime.Now
            });
            db.SaveChanges();
            return Json(new { success = true, message = lang["Đã nhận lời nhắn của bạn. Đây là web demo nên có thể sẽ không có phản hồi."] });
        }

        // ===== Trang quản lý =====
        [AdminOnly]
        public ActionResult Index() => View(db.CONTACTs.AsNoTracking().OrderByDescending(c => c.ID).ToList());

        [AdminOnly, HttpPost]
        public ActionResult MarkRead(int id)
        {
            db.CONTACTs.Where(c => c.ID == id).ExecuteUpdate(s => s.SetProperty(c => c.DAXEM, true));
            return RedirectToAction("Index");
        }

        [AdminOnly, HttpPost]
        public ActionResult Delete(int id)
        {
            db.CONTACTs.Where(c => c.ID == id).ExecuteDelete();
            return RedirectToAction("Index");
        }
    }
}
