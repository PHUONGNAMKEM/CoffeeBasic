using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DOAN_CLOUND.Controllers
{
    [AdminOnly]
    public class CategoryController(WebCafeDataContext db, Lang lang) : Controller
    {
        // Thêm category
        [HttpGet] 
        public ActionResult Create_Category()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create_Category(CATEGORy category)
        {
            KiemTra(category);
            if (ModelState.IsValid)
            {
                try
                {
                    db.CATEGORies.Add(category); // Thêm đối tượng vào bảng CATEGORIES
                    db.SaveChanges(); // Lưu thay đổi vào cơ sở dữ liệu

                    return RedirectToAction("Index_Category", "Home");
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", lang["Có lỗi xảy ra khi lưu dữ liệu."]);
                }
            }
            return View(category);
        }

        // Xóa category
        [HttpGet]
        public ActionResult Delete_Category(int id)
        {
            CATEGORy category = db.CATEGORies.SingleOrDefault(c => c.ID == id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost, ActionName("Delete_Category")]
        public ActionResult Delete_CategoryConfirmed(int id)
        {
            CATEGORy category = db.CATEGORies.SingleOrDefault(c => c.ID == id);
            if (category == null)
            {
                return NotFound();
            }
            db.CATEGORies.Remove(category);
            try { db.SaveChanges(); }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", lang["Không thể xoá vì đang được dùng ở nơi khác."]);
                return View(category);
            }
            return RedirectToAction("Index_Category", "Home");
        }

        // Sửa category
        [HttpGet]
        public ActionResult Update_Category(int id)
        {
            CATEGORy category = db.CATEGORies.SingleOrDefault(c => c.ID == id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        public ActionResult Update_Category(CATEGORy updatedCategory)
        {
            CATEGORy category = db.CATEGORies.SingleOrDefault(c => c.ID == updatedCategory.ID);
            if (category == null)
            {
                return NotFound();
            }

            KiemTra(updatedCategory);
            if (!ModelState.IsValid) return View(updatedCategory);
            category.NAME = updatedCategory.NAME;
            db.SaveChanges(); // Lưu lại thay đổi (này là với linQ nha)
            return RedirectToAction("Index_Category", "Home");
        }

        private void KiemTra(CATEGORy category)
        {
            ModelState.Translate(lang);
            if (string.IsNullOrWhiteSpace(category.NAME)) ModelState.AddModelError("NAME", lang["Vui lòng nhập tên danh mục."]);
            else if (db.CATEGORies.Any(c => c.NAME == category.NAME && c.ID != category.ID))
                ModelState.AddModelError("NAME", lang["Tên danh mục đã tồn tại. Vui lòng chọn tên khác."]);
        }
    }
}
