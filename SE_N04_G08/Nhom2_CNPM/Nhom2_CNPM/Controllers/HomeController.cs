using Nhom2_CNPM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nhom2_CNPM.Controllers
{
    public class HomeController : Controller
    {
        private DBToyEntities db = new DBToyEntities();

        public ActionResult Home()
        {
            var products = db.TOYs.ToList();
            return View(products);
        }

        public ActionResult BanhTheoLoai(string id)
        {
            var products = db.TOYs
                .Where(p => p.MaDanhMuc == id)
                .ToList();

            return View("Home", products); // View hiển thị danh sách bánh
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}