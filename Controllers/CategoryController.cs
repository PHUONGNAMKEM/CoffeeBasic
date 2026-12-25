using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DOAN_CLOUND.Controllers
{
    [AdminOnly]
    public class CategoryController(WebCafeDataContext db) : Controller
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
            if (ModelState.IsValid)
            {
                try
                {
                    var existingCategory = db.CATEGORies.FirstOrDefault(c => c.NAME ==  category.NAME);
                    if (existingCategory != null)
                    {
                        ModelState.AddModelError("", "Tên danh mục đã tồn tại. Vui lòng chọn tên khác.");
                        return View(category);
                    }
                    db.CATEGORies.Add(category); // Thêm đối tượng vào bảng CATEGORIES
                    db.SaveChanges(); // Lưu thay đổi vào cơ sở dữ liệu

                    return RedirectToAction("Index_Category", "Home");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Có lỗi xảy ra khi lưu danh mục: " + ex.Message);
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
            db.SaveChanges();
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

            category.NAME = updatedCategory.NAME;
            db.SaveChanges(); // Lưu lại thay đổi (này là với linQ nha)
            return RedirectToAction("Index_Category", "Home");
        }

    }
}