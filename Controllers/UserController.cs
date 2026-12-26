using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DOAN_CLOUND.Controllers
{
    [AdminOnly]
    public class UserController(WebCafeDataContext db, IPasswordHasher<USER> hasher, Lang lang) : Controller
    {
        // Thêm user
        [HttpGet]
        public ActionResult Create_User()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create_User(USER user)
        {
            KiemTra(user);
            if (string.IsNullOrWhiteSpace(user.USERNAME)) ModelState.AddModelError("USERNAME", lang["Vui lòng nhập tên đăng nhập."]);
            if (string.IsNullOrEmpty(user.PASSWORD)) ModelState.AddModelError("PASSWORD", lang["Vui lòng nhập mật khẩu."]);
            if (ModelState.IsValid)
            {
                try
                {
                    user.PASSWORD = hasher.HashPassword(user, user.PASSWORD);
                    db.USERs.Add(user);
                    db.SaveChanges(); // Lưu thay đổi vào cơ sở dữ liệu

                    return RedirectToAction("Index_User", "Home");
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", lang["Có lỗi xảy ra khi lưu dữ liệu."]);
                }
            }
            return View(user);
        }

        // Xóa user
        [HttpGet]
        public ActionResult Delete_User(int id)
        {
            USER user = db.USERs.SingleOrDefault(c => c.ID == id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [HttpPost, ActionName("Delete_User")]
        public ActionResult Delete_UserConfirmed(int id)
        {
            USER user = db.USERs.SingleOrDefault(c => c.ID == id);
            if (user == null)
            {
                return NotFound();
            }
            if (id == HttpContext.Session.GetInt32(SessionHelper.UserId))
            {
                ModelState.AddModelError("", lang["Không thể xoá tài khoản đang đăng nhập."]);
                return View(user);
            }
            db.USERs.Remove(user);
            try { db.SaveChanges(); }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", lang["Không thể xoá vì đang được dùng ở nơi khác."]);
                return View(user);
            }
            return RedirectToAction("Index_User", "Home");
        }

        // Sửa user
        [HttpGet]
        public ActionResult Update_User(int id)
        {
            USER user = db.USERs.SingleOrDefault(c => c.ID == id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [HttpPost]
        public ActionResult Update_User(USER updatedUser)
        {
            USER user = db.USERs.SingleOrDefault(c => c.ID == updatedUser.ID);
            if (user == null)
            {
                return NotFound();
            }

            KiemTra(updatedUser);
            if (user.ID == HttpContext.Session.GetInt32(SessionHelper.UserId) && updatedUser.ROLE != "ADMIN")
                ModelState.AddModelError("ROLE", lang["Không thể tự bỏ quyền quản lý của chính mình."]);
            // Khách mẫu không có tên đăng nhập thì được để trống, tài khoản đang dùng thì không
            if (user.USERNAME != null && string.IsNullOrWhiteSpace(updatedUser.USERNAME))
                ModelState.AddModelError("USERNAME", lang["Vui lòng nhập tên đăng nhập."]);
            if (!ModelState.IsValid) return View(updatedUser);
            user.HOTEN = updatedUser.HOTEN;
            user.CHUCVU = updatedUser.CHUCVU;
            user.MANV_QUANLY = updatedUser.MANV_QUANLY;
            user.NGAYSINH = updatedUser.NGAYSINH;
            user.GIOITINH = updatedUser.GIOITINH;
            user.CMND = updatedUser.CMND;
            user.EMAIL = updatedUser.EMAIL;
            user.ROLE = updatedUser.ROLE;
            user.DIACHI = updatedUser.DIACHI;
            user.SODT = updatedUser.SODT;
            user.USERNAME = updatedUser.USERNAME;
            if (!string.IsNullOrEmpty(updatedUser.PASSWORD)) // để trống = giữ mật khẩu cũ
                user.PASSWORD = hasher.HashPassword(user, updatedUser.PASSWORD);   
            db.SaveChanges(); // Lưu lại thay đổi (này là với linQ nha)
            return RedirectToAction("Index_User", "Home");
        }

        private void KiemTra(USER user)
        {
            ModelState.Translate(lang);
            user.ROLE = string.IsNullOrWhiteSpace(user.ROLE) ? "USER" : user.ROLE.Trim().ToUpperInvariant();
            if (user.ROLE is not ("ADMIN" or "USER")) ModelState.AddModelError("ROLE", lang["Vai trò phải là ADMIN hoặc USER."]);
            if (!string.IsNullOrEmpty(user.USERNAME) && db.USERs.Any(u => u.USERNAME == user.USERNAME && u.ID != user.ID))
                ModelState.AddModelError("USERNAME", lang["Username đã tồn tại. Vui lòng chọn tên khác."]);
            if (user.MANV_QUANLY != null && (user.MANV_QUANLY == user.ID || !db.USERs.Any(u => u.ID == user.MANV_QUANLY)))
                ModelState.AddModelError("MANV_QUANLY", lang["Không có người quản lý này."]);
        }
    }
}
