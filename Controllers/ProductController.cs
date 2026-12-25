using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DOAN_CLOUND.Controllers
{
    [AdminOnly]
    public class ProductController(WebCafeDataContext db, ProductImages images, Lang lang) : Controller
    {
        // Thêm Order
        [HttpGet]
        public ActionResult Create_Product()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create_Product(PRODUCT product, IFormFile imageFile)
        {
            CheckImage(imageFile);
            if (ModelState.IsValid)
            {
                try
                {
                    var existingProduct = db.PRODUCTs.FirstOrDefault(c => c.TENHANG == product.TENHANG);
                    if (existingProduct != null)
                    {
                        ModelState.AddModelError("", lang["Tên món đã tồn tại. Vui lòng chọn tên khác."]);
                        return View(product);
                    }
                    if (imageFile != null) product.HINHANH = images.Save(imageFile);
                    db.PRODUCTs.Add(product); // Thêm đối tượng vào bảng PRODUCTs
                    db.SaveChanges(); // Lưu thay đổi vào cơ sở dữ liệu

                    return RedirectToAction("Index_Products", "Home");
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", lang["Có lỗi xảy ra khi lưu dữ liệu."]);
                }
            }
            return View(product);
        }

        // Xóa Order
        [HttpGet]
        public ActionResult Delete_Product(int id)
        {
            PRODUCT product = db.PRODUCTs.SingleOrDefault(c => c.ID == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpPost, ActionName("Delete_Product")]
        public ActionResult Delete_ProductConfirmed(int id)
        {
            PRODUCT product = db.PRODUCTs.SingleOrDefault(c => c.ID == id);
            if (product == null)
            {
                return NotFound();
            }
            db.PRODUCTs.Remove(product);
            try { db.SaveChanges(); }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", lang["Không thể xoá vì đang được dùng ở nơi khác."]);
                return View(product);
            }
            images.Delete(product.HINHANH);
            return RedirectToAction("Index_Products", "Home");
        }

        // Sửa Order
        [HttpGet]
        public ActionResult Update_Product(int id)
        {
            PRODUCT product = db.PRODUCTs.SingleOrDefault(c => c.ID == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpPost]
        public ActionResult Update_Product(PRODUCT updatedProduct, IFormFile imageFile)
        {
            PRODUCT product = db.PRODUCTs.SingleOrDefault(c => c.ID == updatedProduct.ID);
            if (product == null)
            {
                return NotFound();
            }

            CheckImage(imageFile);
            if (!ModelState.IsValid)
            {
                updatedProduct.HINHANH = product.HINHANH;
                return View(updatedProduct);
            }

            product.TENHANG = updatedProduct.TENHANG;
            product.DVT = updatedProduct.DVT;
            product.CATE_ID = updatedProduct.CATE_ID;
            if (imageFile != null) // không chọn ảnh mới thì giữ ảnh cũ
            {
                images.Delete(product.HINHANH);
                product.HINHANH = images.Save(imageFile);
            }
            product.GIA = updatedProduct.GIA;
            db.SaveChanges(); // Lưu lại thay đổi (này là với linQ nha)
            return RedirectToAction("Index_Products", "Home");
        }

        private void CheckImage(IFormFile file)
        {
            if (file != null && !ProductImages.IsAllowed(file))
                ModelState.AddModelError("HINHANH", lang["Vui lòng chọn ảnh .jpg, .jpeg, .png, .gif hoặc .webp."]);
        }

        public ActionResult Search(string name)
        {
            name ??= "";
            List<PRODUCT> item = db.PRODUCTs.Where(sp => sp.TENHANG.Contains(name)).ToList();
            return View(item);
        }
    }
}
