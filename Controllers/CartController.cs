using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DOAN_CLOUND.Controllers
{
    [AdminOnly]
    public class CartController(WebCafeDataContext db) : Controller
    {
        public ActionResult SanPham()
        {
            var listProduct = db.PRODUCTs.ToList();
            return View(listProduct);
        }
    }
}