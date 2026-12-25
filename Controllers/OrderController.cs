using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DOAN_CLOUND.Controllers
{
    [AdminOnly]
    public class OrderController(WebCafeDataContext db, Lang lang) : Controller
    {
        // Thêm Order
        [HttpGet]
        public ActionResult Create_Order()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create_Order(ORDER order)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existingOrder = db.ORDERs.FirstOrDefault(o => o.MAHOADON == order.MAHOADON);
                    if (existingOrder != null)
                    {
                        ModelState.AddModelError("", lang["Hóa đơn đã tồn tại. Vui lòng chọn hóa đơn khác."]);
                        return View(order);
                    }
                    db.ORDERs.Add(order); // Thêm đối tượng vào bảng ORDER
                    db.SaveChanges(); // Lưu thay đổi vào cơ sở dữ liệu

                    return RedirectToAction("Index_Order", "Home");
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", lang["Có lỗi xảy ra khi lưu dữ liệu."]);
                }
            }
            return View(order);
        }

        // Xóa Order
        [HttpGet]
        public ActionResult Delete_Order(int mahoadon)
        {
            ORDER order = db.ORDERs.SingleOrDefault(c => c.MAHOADON == mahoadon);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }

        [HttpPost, ActionName("Delete_Order")]
        public ActionResult Delete_OrderConfirmed(int mahoadon)
        {
            ORDER order = db.ORDERs.SingleOrDefault(c => c.MAHOADON == mahoadon);
            if (order == null)
            {
                return NotFound();
            }
            // Chi tiết thuộc về đơn hàng nên xoá cùng
            using var tran = db.Database.BeginTransaction();
            db.ORDER_DETAILs.RemoveRange(db.ORDER_DETAILs.Where(x => x.MAHOADON == mahoadon));
            db.SaveChanges();
            db.Entry(order).Reload(); // trigger vừa đổi TONGGIA
            db.ORDERs.Remove(order);
            db.SaveChanges();
            tran.Commit();
            return RedirectToAction("Index_Order", "Home");
        }

        // Sửa Order
        [HttpGet]
        public ActionResult Update_Order(int mahoadon)
        {
            ORDER order = db.ORDERs.SingleOrDefault(c => c.MAHOADON == mahoadon);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }

        [HttpPost]
        public ActionResult Update_Order(ORDER updatedOrder)
        {
            ORDER order = db.ORDERs.SingleOrDefault(c => c.MAHOADON == updatedOrder.MAHOADON);
            if (order == null)
            {
                return NotFound();
            }

            order.MAKH = updatedOrder.MAKH;
            order.NGAYLAP = updatedOrder.NGAYLAP;
            order.TONGGIA = updatedOrder.TONGGIA;
            db.SaveChanges(); // Lưu lại thay đổi (này là với linQ nha)
            return RedirectToAction("Index_Order", "Home");
        }
    }
}
