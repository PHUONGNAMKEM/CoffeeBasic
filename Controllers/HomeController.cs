using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DOAN_CLOUND.Controllers
{
    public class HomeController(WebCafeDataContext db, IPasswordHasher<USER> hasher, Lang lang) : Controller
    {
        public ActionResult about() => View();
        public ActionResult blog_single(int id = 1)
        {
            var post = Array.Find(BlogPost.All, p => p.Id == id);
            return post == null ? NotFound() : View(post);
        }

        public ActionResult blog() => View();
        // Ba trang mẫu của template, chuyển sang trang thật
        public ActionResult cart() => RedirectToAction("GioHang");
        public ActionResult checkout() => RedirectToAction("DatHang");
        public ActionResult product_single() => RedirectToAction("shop");
        public ActionResult contact() => View();
        public ActionResult services() => View();

        public ActionResult menu() => View(db.PRODUCTs.AsNoTracking().ToList());
        public ActionResult shop() => View(db.PRODUCTs.AsNoTracking().ToList());
        public ActionResult index() => View(db.PRODUCTs.AsNoTracking().ToList());

        // ===== Trang quản lý =====
        [AdminOnly] public ActionResult Index_Products() => View(db.PRODUCTs.AsNoTracking().ToList());
        [AdminOnly] public ActionResult Index_Category() => View(db.CATEGORies.AsNoTracking().ToList());
        [AdminOnly] public ActionResult Index_User() => View(db.USERs.AsNoTracking().ToList());
        [AdminOnly]
        public ActionResult Index_Order()
        {
            ViewBag.TenKhach = db.USERs.Where(u => db.ORDERs.Any(o => o.MAKH == u.ID)).ToDictionary(u => u.ID, u => u.HOTEN);
            return View(db.ORDERs.AsNoTracking().ToList());
        }

        [AdminOnly]
        public ActionResult Index_Order_Details()
        {
            ViewBag.TenMon = db.PRODUCTs.ToDictionary(p => p.ID, p => p.TENHANG);
            return View(db.ORDER_DETAILs.AsNoTracking().ToList());
        }

        [AdminOnly]
        public ActionResult Index_Order_Details_Id(int mahd)
        {
            ViewBag.TenMon = db.PRODUCTs.ToDictionary(p => p.ID, p => p.TENHANG);
            return View(db.ORDER_DETAILs.AsNoTracking().Where(x => x.MAHOADON == mahd).ToList());
        }

        // ===== Đăng ký, đăng nhập =====
        [HttpGet]
        public ActionResult DangKy() => View();

        [HttpPost]
        public ActionResult DangKy(IFormCollection fc)
        {
            string hoten = fc["HotenKH"], dienthoai = fc["Dienthoai"], email = fc["Email"], diachi = fc["Diachi"];
            string taikhoan = fc["TenDN"], matkhau = fc["Matkhau"];
            bool kiemtra = true;

            if (string.IsNullOrEmpty(hoten)) { ViewData["Loi1"] = lang["Vui lòng nhập họ tên."]; kiemtra = false; }
            if (string.IsNullOrEmpty(dienthoai)) { ViewData["Loi5"] = lang["Vui lòng nhập số điện thoại."]; kiemtra = false; }
            if (string.IsNullOrEmpty(taikhoan)) { ViewData["Loi2"] = lang["Vui lòng nhập tên đăng nhập."]; kiemtra = false; }
            else if (db.USERs.Any(u => u.USERNAME == taikhoan)) { ViewData["Loi2"] = lang["Tên đăng nhập đã tồn tại."]; kiemtra = false; }
            if (string.IsNullOrEmpty(matkhau)) { ViewData["Loi3"] = lang["Vui lòng nhập mật khẩu."]; kiemtra = false; }
            if (kiemtra && matkhau != fc["ReMatkhau"]) { ViewData["Loi4"] = lang["Mật khẩu nhập lại không khớp."]; kiemtra = false; }
            if (hoten?.Length > 100 || dienthoai?.Length > 20 || email?.Length > 100 || diachi?.Length > 200
                || taikhoan?.Length > 50 || matkhau?.Length > 100)
            {
                ViewData["Loi1"] = lang["Thông tin nhập quá dài."];
                kiemtra = false;
            }
            if (!kiemtra) return View();

            var user = new USER
            {
                HOTEN = hoten, DIACHI = diachi, EMAIL = email, SODT = dienthoai, USERNAME = taikhoan, ROLE = "USER"
            };
            user.PASSWORD = hasher.HashPassword(user, matkhau);
            db.USERs.Add(user);
            db.SaveChanges();
            return RedirectToAction("DangNhap", "Home");
        }

        [HttpGet]
        public ActionResult DangNhap() => View();

        [HttpPost]
        public ActionResult DangNhap(IFormCollection fc, string returnUrl)
        {
            string taikhoan = fc["TenDN"], matkhau = fc["Matkhau"];
            bool kiemtra = true;
            if (string.IsNullOrEmpty(taikhoan)) { ViewData["Loi1"] = lang["Vui lòng nhập tên đăng nhập."]; kiemtra = false; }
            if (string.IsNullOrEmpty(matkhau)) { ViewData["Loi2"] = lang["Vui lòng nhập mật khẩu."]; kiemtra = false; }
            if (!kiemtra) return View();

            var us = db.USERs.AsNoTracking().FirstOrDefault(c => c.USERNAME == taikhoan);
            if (us?.PASSWORD == null || hasher.VerifyHashedPassword(us, us.PASSWORD, matkhau) == PasswordVerificationResult.Failed)
            {
                ViewBag.TB = lang["Đăng nhập thất bại, sai tài khoản hoặc mật khẩu."];
                return View();
            }

            HttpContext.Session.SetInt32(SessionHelper.UserId, us.ID);
            HttpContext.Session.SetString(SessionHelper.UserName, us.USERNAME);
            HttpContext.Session.SetString(SessionHelper.Role, us.ROLE ?? "USER");
            // Quay lại trang đang mở dở trước khi bị yêu cầu đăng nhập
            if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            if (us.ROLE == "ADMIN") return RedirectToAction("Index_Products", "Home");
            // Đang chọn món dở thì đưa về giỏ hàng để đặt tiếp
            return RedirectToAction(HttpContext.Session.LayGioHang().Count > 0 ? "GioHang" : "index", "Home");
        }

        public ActionResult DangXuat()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("index", "Home");
        }

        /// <summary>Trang báo lỗi 404, 400... (Program.cs chuyển tới đây, giữ nguyên mã lỗi).</summary>
        public ActionResult Loi()
        {
            if (Response.StatusCode == 200) Response.StatusCode = 404;
            return View(Response.StatusCode);
        }

        // ===== Giỏ hàng =====
        /// <summary>
        /// Giỏ hàng lưu tên và giá lúc chọn món. Cập nhật lại theo thực đơn hiện tại, bỏ món đã ngừng bán.
        /// Trả về true nếu có thay đổi, kèm thông báo cho khách.
        /// </summary>
        private bool LamMoiGioHang()
        {
            var gio = HttpContext.Session.LayGioHang();
            var ids = gio.Select(x => x.Id_san_pham).ToList();
            var mon = db.PRODUCTs.AsNoTracking().Where(p => ids.Contains(p.ID)).ToDictionary(p => p.ID);
            var doi = gio.RemoveAll(x => !mon.ContainsKey(x.Id_san_pham)) > 0;
            foreach (var x in gio)
            {
                var hienTai = new GioHang(mon[x.Id_san_pham]);
                if (x.Dongia != hienTai.Dongia) doi = true;
                (x.Ten_san_pham, x.Anhbia, x.Dongia) = (hienTai.Ten_san_pham, hienTai.Anhbia, hienTai.Dongia);
            }
            HttpContext.Session.LuuGioHang(gio);
            if (doi) TempData["ThongBao"] = lang["Thực đơn vừa thay đổi nên giỏ hàng đã được cập nhật. Bạn kiểm tra lại nhé."];
            return doi;
        }

        public ActionResult GioHang()
        {
            LamMoiGioHang();
            var gio = HttpContext.Session.LayGioHang();
            if (gio.Count == 0) return RedirectToAction("GioHangRong", "Home");
            ViewBag.tongtien = gio.Sum(x => x.Thanhtien);
            ViewBag.soluong = gio.Sum(x => x.Soluong);
            return View(gio);
        }

        public ActionResult GioHangRong() => View();

        public ActionResult ThemGioHang(int id, string strUrl)
        {
            var gio = HttpContext.Session.LayGioHang();
            var dong = gio.Find(sp => sp.Id_san_pham == id);
            if (dong == null)
            {
                var sanpham = db.PRODUCTs.Find(id);
                if (sanpham == null) return NotFound();
                gio.Add(new GioHang(sanpham));
            }
            else dong.Soluong = Math.Min(dong.Soluong + 1, 999);
            HttpContext.Session.LuuGioHang(gio);
            // Chỉ quay về trang trong web, không nhận địa chỉ ngoài
            return Redirect((Url.IsLocalUrl(strUrl) ? strUrl : "/") + "#menu-scroll");
        }

        public ActionResult XoaGioHang(int id)
        {
            var gio = HttpContext.Session.LayGioHang();
            gio.RemoveAll(sp => sp.Id_san_pham == id);
            HttpContext.Session.LuuGioHang(gio);
            return RedirectToAction("GioHang", "Home");
        }

        public ActionResult DeleteAll()
        {
            HttpContext.Session.LuuGioHang(null);
            return RedirectToAction("GioHangRong", "Home");
        }

        [HttpPost]
        public ActionResult UpdateGioHang(int id, int txtsoluong)
        {
            var gio = HttpContext.Session.LayGioHang();
            var sanpham = gio.Find(sp => sp.Id_san_pham == id);
            if (sanpham == null || txtsoluong < 1 || txtsoluong > 999) return BadRequest();
            sanpham.Soluong = txtsoluong;
            HttpContext.Session.LuuGioHang(gio);
            return Json(new
            {
                totalAmount = lang.Money(sanpham.Thanhtien),
                cartTotal = lang.Money(gio.Sum(x => x.Thanhtien)),
                quantityTotal = gio.Sum(x => x.Soluong)
            });
        }

        // ===== Đặt hàng =====
        [HttpGet]
        public ActionResult DatHang()
        {
            var user = db.USERs.Find(HttpContext.Session.GetInt32(SessionHelper.UserId) ?? 0);
            if (user == null) return RedirectToAction("DangNhap", "Home");
            if (LamMoiGioHang()) return RedirectToAction("GioHang", "Home");
            var gio = HttpContext.Session.LayGioHang();
            if (gio.Count == 0) return RedirectToAction("menu", "Home");

            ViewBag.TongSoLuong = gio.Sum(x => x.Soluong);
            ViewBag.TongThanhTien = gio.Sum(x => x.Thanhtien);
            ViewBag.makh = user.ID;
            ViewBag.hoten = user.HOTEN;
            ViewBag.dienthoai = user.SODT;
            ViewBag.email = user.EMAIL;
            ViewBag.diachi = user.DIACHI;
            return View(gio);
        }

        [HttpPost]
        public ActionResult DatHang(IFormCollection fc)
        {
            var user = db.USERs.Find(HttpContext.Session.GetInt32(SessionHelper.UserId) ?? 0);
            if (user == null) return RedirectToAction("DangNhap", "Home");
            if (LamMoiGioHang()) return RedirectToAction("GioHang", "Home");
            var gio = HttpContext.Session.LayGioHang();
            if (gio.Count == 0) return RedirectToAction("menu", "Home");

            using var tran = db.Database.BeginTransaction();
            var order = new ORDER { MAKH = user.ID, NGAYLAP = VnTime.Now, TONGGIA = 0 };
            db.ORDERs.Add(order);
            db.SaveChanges();
            foreach (var item in gio)
                db.ORDER_DETAILs.Add(new ORDER_DETAIL
                {
                    MAHOADON = order.MAHOADON, MASP = item.Id_san_pham, SOLUONG = item.Soluong, GIA = (decimal)item.Dongia
                });
            db.SaveChanges(); // trigger trong database tự tính lại TONGGIA
            tran.Commit();
            HttpContext.Session.LuuGioHang(null);
            return RedirectToAction("XacNhanDonHang", "Home");
        }

        public ActionResult XacNhanDonHang() => View();

        /// <summary>Đơn hàng và lịch đặt bàn của khách đang đăng nhập.</summary>
        public ActionResult LichSu()
        {
            var id = HttpContext.Session.GetInt32(SessionHelper.UserId);
            if (id == null) return RedirectToAction("DangNhap", "Home", new { returnUrl = "/Home/LichSu" });
            var orders = db.ORDERs.AsNoTracking().Where(o => o.MAKH == id).OrderByDescending(o => o.MAHOADON).ToList();
            var lines = (from d in db.ORDER_DETAILs
                         join o in db.ORDERs on d.MAHOADON equals o.MAHOADON
                         join p in db.PRODUCTs on d.MASP equals p.ID
                         where o.MAKH == id
                         select new { d.MAHOADON, Line = new OrderLine(p.TENHANG, p.HINHANH, d.SOLUONG ?? 0, d.GIA ?? 0) })
                .ToList().ToLookup(x => x.MAHOADON, x => x.Line);
            return View(new HistoryPage(
                orders.Select(o => new OrderHistory(o.MAHOADON, o.NGAYLAP, o.TONGGIA ?? 0, lines[o.MAHOADON].ToList())).ToList(),
                db.BOOKINGs.AsNoTracking().Where(b => b.MAKH == id).OrderByDescending(b => b.THOIGIAN).ToList()));
        }
    }
}
