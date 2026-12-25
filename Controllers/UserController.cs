using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DOAN_CLOUND.Controllers
{
    [AdminOnly]
    public class UserController(WebCafeDataContext db, IPasswordHasher<USER> hasher) : Controller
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
            if (ModelState.IsValid)
            {
                try
                {
                    var existingUser = db.USERs.FirstOrDefault(c => c.USERNAME == user.USERNAME);
                    if (existingUser != null)
                    {
                        ModelState.AddModelError("", "Username đã tồn tại. Vui lòng chọn tên khác.");
                        return View(user);
                    }
                    if (string.IsNullOrEmpty(user.PASSWORD))
                    {
                        ModelState.AddModelError("PASSWORD", "Vui lòng nhập mật khẩu.");
                        return View(user);
                    }
                    user.PASSWORD = hasher.HashPassword(user, user.PASSWORD);
                    db.USERs.Add(user);
                    db.SaveChanges(); // Lưu thay đổi vào cơ sở dữ liệu

                    return RedirectToAction("Index_User", "Home");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Có lỗi xảy ra khi lưu dữ liệu người dùng: " + ex.Message);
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
            db.USERs.Remove(user);
            db.SaveChanges();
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
    }
}