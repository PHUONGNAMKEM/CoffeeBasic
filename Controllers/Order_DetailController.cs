using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DOAN_CLOUND.Controllers
{
    [AdminOnly]
    public class Order_DetailController(WebCafeDataContext db, Lang lang) : Controller
    {
        // Thêm Order Detail
        [HttpGet]
        public ActionResult Create_Order_Detail(int? mahoadon) => View(new ORDER_DETAIL { MAHOADON = mahoadon ?? 0 });

        [HttpPost]
        public ActionResult Create_Order_Detail(ORDER_DETAIL detail)
        {
            KiemTra(detail);
            var product = db.PRODUCTs.Find(detail.MASP);
            if (product == null) ModelState.AddModelError("MASP", lang["Không có món này."]);
            if (!db.ORDERs.Any(o => o.MAHOADON == detail.MAHOADON)) ModelState.AddModelError("MAHOADON", lang["Không có đơn hàng này."]);
            else if (db.ORDER_DETAILs.Any(x => x.MAHOADON == detail.MAHOADON && x.MASP == detail.MASP))
                ModelState.AddModelError("MASP", lang["Món này đã có trong đơn hàng."]);
            if (!ModelState.IsValid) return View(detail);

            detail.GIA ??= (decimal)(product.GIA ?? 0);
            db.ORDER_DETAILs.Add(detail);
            db.SaveChanges();
            return RedirectToAction("Index_Order_Details", "Home");
        }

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

            KiemTra(updatedOrder_Details);
            if (!ModelState.IsValid)
            {
                updatedOrder_Details.GIA = order_detail.GIA; // form không gửi giá, chỉ hiện
                return View(updatedOrder_Details);
            }
            order_detail.SOLUONG = updatedOrder_Details.SOLUONG;
            db.SaveChanges(); // Lưu lại thay đổi (này là với linQ nha)
            return RedirectToAction("Index_Order_Details", "Home");
        }

        private void KiemTra(ORDER_DETAIL detail)
        {
            ModelState.Translate(lang);
            if (detail.SOLUONG is null or < 1 or > 100_000) ModelState.AddModelError("SOLUONG", lang["Số lượng phải từ 1 trở lên."]);
            if (!FormCheck.IsPrice((double?)detail.GIA)) ModelState.AddModelError("GIA", lang["Giá không hợp lệ."]);
        }
    }
}
