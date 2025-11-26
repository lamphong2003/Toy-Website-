using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Nhom2_CNPM.Models;
using System.IO;
using System.Data.Entity.Validation;

namespace Nhom2_CNPM.Areas.Admin.Controllers
{
    public class TOYsController : Controller
    {
        private DBToyEntities db = new DBToyEntities();

        // GET: Admin/TOYs
        public ActionResult Index()
        {
            var bANHs = db.TOYs.Include(b => b.DANHMUC).Include(b => b.KHUYENMAI);
            return View(bANHs.ToList());
        }

        // GET: Admin/TOYs/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TOY bANH = db.TOYs.Find(id);
            if (bANH == null)
            {
                return HttpNotFound();
            }
            return View(bANH);
        }

        // GET: Admin/TOYs/Create
        public ActionResult Create()
        {
            ViewBag.MaDanhMuc = new SelectList(db.DANHMUCs, "MaDanhMuc", "MaDanhMuc");
            ViewBag.MaKM = new SelectList(db.KHUYENMAIs, "MaKM", "MaKM");
            return View();
        }

        // POST: Admin/TOYs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaToy,TenToy,SoLuong,HinhAnh,GiaGoc,MoTa,NgayTao,VAT,GiaKM,MaDanhMuc,MaKM")] TOY bANH)
        {
            if (ModelState.IsValid)
            {
                // Áp dụng khuyến mãi nếu có
                if (!string.IsNullOrEmpty(bANH.MaKM))
                {
                    var km = db.KHUYENMAIs.Find(bANH.MaKM);
                    if (km != null)
                    {
                        bANH.GiaKM = bANH.GiaGoc * (decimal)(1 - km.PhanTramGiam / 100);
                    }
                }
                else
                {
                    bANH.GiaKM = bANH.GiaGoc;
                }

                db.TOYs.Add(bANH);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // Load lại ViewBag nếu ModelState sai
            ViewBag.MaDanhMuc = new SelectList(db.DANHMUCs, "MaDanhMuc", "MaDanhMuc", bANH.MaDanhMuc);
            ViewBag.MaKM = new SelectList(db.KHUYENMAIs, "MaKM", "MaKM", bANH.MaKM);
            return View(bANH);
        }

        // GET: Admin/TOYs/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TOY bANH = db.TOYs.Find(id);
            if (bANH == null)
            {
                return HttpNotFound();
            }
            ViewBag.MaDanhMuc = new SelectList(db.DANHMUCs, "MaDanhMuc", "TenDanhMuc", bANH.MaDanhMuc);
            ViewBag.MaKM = new SelectList(db.KHUYENMAIs, "MaKM", "TenKM", bANH.MaKM);
            return View(bANH);
        }

        // POST: Admin/TOYs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaToy,TenToy,SoLuong,HinhAnh,GiaGoc,MoTa,NgayTao,VAT,GiaKM,MaDanhMuc,MaKM")] TOY bANH)
        {
            if (ModelState.IsValid)
            {
                // Áp dụng khuyến mãi nếu có
                if (!string.IsNullOrEmpty(bANH.MaKM))
                {
                    var km = db.KHUYENMAIs.Find(bANH.MaKM);
                    if (km != null)
                    {
                        bANH.GiaKM = bANH.GiaGoc * (decimal)(1 - km.PhanTramGiam / 100);
                    }
                }
                else
                {
                    bANH.GiaKM = bANH.GiaGoc;
                }

                db.Entry(bANH).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MaDanhMuc = new SelectList(db.DANHMUCs, "MaDanhMuc", "TenDanhMuc", bANH.MaDanhMuc);
            ViewBag.MaKM = new SelectList(db.KHUYENMAIs, "MaKM", "TenKM", bANH.MaKM);
            return View(bANH);
        }

        // GET: Admin/TOYs/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TOY bANH = db.TOYs.Find(id);
            if (bANH == null)
            {
                return HttpNotFound();
            }
            return View(bANH);
        }

        // POST: Admin/TOYs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            TOY bANH = db.TOYs.Find(id);
            db.TOYs.Remove(bANH);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
