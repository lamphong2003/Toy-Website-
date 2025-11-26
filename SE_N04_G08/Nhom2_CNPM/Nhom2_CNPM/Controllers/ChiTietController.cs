using Nhom2_CNPM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nhom2_CNPM.Controllers
{
    public class ChiTietController : Controller
    {
        private DBToyEntities db = new DBToyEntities();
        // GET: Toy
        public ActionResult Index()
        {
            var products = db.TOYs.ToList(); // Lấy tất cả sản phẩm
            return View(products); // Truyền danh sách sản phẩm tới View
        }
        public ActionResult ChiTiet(String id)
        {
            var sanPham = db.TOYs.Find(id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }

            return View("ChiTiet", sanPham);
        }
    }
}