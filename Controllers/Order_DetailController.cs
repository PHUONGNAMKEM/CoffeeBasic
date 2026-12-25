using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DOAN_CLOUND.Controllers
{
    [AdminOnly]
    public class Order_DetailController(WebCafeDataContext db) : Controller
    {
        // Xóa Order Detail
        [HttpGet]
        public ActionResult Delete_Order_Detail(int mahoadon, int masp)
        {
            ORDER_DETAIL order_detail = db.ORDER_DETAILs.SingleOrDefault(c => c.MAHOADON == mahoadon && c.MASP == masp);
            if (order_detail == null)
            {
                return NotFound();
            }
            return View(order_detail);
        }

        [HttpPost, ActionName("Delete_Order_Detail")]
        public ActionResult Delete_Order_DetailConfirmed(int mahoadon, int masp)
        {
            ORDER_DETAIL order_detail = db.ORDER_DETAILs.SingleOrDefault(c => c.MAHOADON == mahoadon && c.MASP == masp);
            if (order_detail == null)
            {
                return NotFound();
            }
            db.ORDER_DETAILs.Remove(order_detail);
            db.SaveChanges();
            return RedirectToAction("Index_Order_Details", "Home");
        }

        // Sửa Order Detail
        [HttpGet]
        public ActionResult Update_Order_Detail(int mahoadon, int masp)
        {
            ORDER_DETAIL order_detail = db.ORDER_DETAILs.SingleOrDefault(c => c.MAHOADON == mahoadon && c.MASP == masp);
            if (order_detail == null)
            {
                return NotFound();
            }
            return View(order_detail);
        }

        [HttpPost]
        public ActionResult Update_Order_Detail(ORDER_DETAIL updatedOrder_Details)
        {
            ORDER_DETAIL order_detail = db.ORDER_DETAILs.SingleOrDefault(c => c.MAHOADON == updatedOrder_Details.MAHOADON && c.MASP == updatedOrder_Details.MASP);
            if (order_detail == null)
            {
                return NotFound();
            }

            order_detail.SOLUONG = updatedOrder_Details.SOLUONG;
            db.SaveChanges(); // Lưu lại thay đổi (này là với linQ nha)
            return RedirectToAction("Index_Order_Details", "Home");
        }
    }
}