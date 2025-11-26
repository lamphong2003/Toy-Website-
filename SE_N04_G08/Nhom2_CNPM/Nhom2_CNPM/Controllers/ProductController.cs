using Nhom2_CNPM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nhom2_CNPM.Controllers
{
    public class ProductController : Controller
    {
        private DBToyEntities db = new DBToyEntities();

        public ActionResult Search(string query)
        {
            var products = db.TOYs
                .Where(p => p.TenToy.Contains(query))
                .Take(10)
                .ToList();

            return PartialView("_SearchResults", products);
        }

        public ActionResult Filter(string sortOrder)
        {
            var products = db.TOYs.AsQueryable(); // Hoặc context bạn đang dùng

            if (sortOrder == "asc")
                products = products.OrderBy(p => p.GiaGoc);
            else if (sortOrder == "desc")
                products = products.OrderByDescending(p => p.GiaGoc);

            return PartialView("Filter", products.ToList());
        }

    }
}