using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DOAN_CLOUND.Controllers
{
    [AdminOnly]
    public class OrderController(WebCafeDataContext db) : Controller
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
                        ModelState.AddModelError("", "Hóa đơn đã tồn tại. Vui lòng chọn hóa đơn khác.");
                        return View(order);
                    }
                    db.ORDERs.Add(order); // Thêm đối tượng vào bảng ORDER
                    db.SaveChanges(); // Lưu thay đổi vào cơ sở dữ liệu

                    return RedirectToAction("Index_Order", "Home");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Có lỗi xảy ra khi lưu hóa đơn: " + ex.Message);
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
            db.ORDERs.Remove(order);
            db.SaveChanges();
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