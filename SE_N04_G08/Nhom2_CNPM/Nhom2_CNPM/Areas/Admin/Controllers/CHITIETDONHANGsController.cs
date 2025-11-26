using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Nhom2_CNPM.Models;

namespace Nhom2_CNPM.Areas.Admin.Controllers
{
    public class CHITIETDONHANGsController : Controller
    {
        private DBToyEntities db = new DBToyEntities();

        // GET: Admin/CHITIETDONHANGs
        public ActionResult Index()
        {
            var cHITIETDONHANGs = db.CHITIETDONHANGs.Include(c => c.TOY).Include(c => c.DONHANG);
            return View(cHITIETDONHANGs.ToList());
        }

        // GET: Admin/CHITIETDONHANGs/Details/5
        public ActionResult Details(string idDonHang, string maToy)
        {
            if (idDonHang == null || maToy == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var ct = db.CHITIETDONHANGs.FirstOrDefault(c => c.IdDonHang == idDonHang && c.MaToy == maToy);
            if (ct == null)
            {
                return HttpNotFound();
            }

            return View(ct);
        }

        // GET: Admin/CHITIETDONHANGs/Create
        public ActionResult Create()
        {
            ViewBag.MaToy = new SelectList(db.TOYs, "MaToy", "TenToy");
            ViewBag.IdDonHang = new SelectList(db.DONHANGs, "IdDonHang", "TrangThai");
            return View();
        }

        // POST: Admin/CHITIETDONHANGs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "SoLuong,ThanhTien,TenBanh,DonGia,IdDonHang,MaBanh")] CHITIETDONHANG cHITIETDONHANG)
        {
            if (ModelState.IsValid)
            {
                db.CHITIETDONHANGs.Add(cHITIETDONHANG);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaToy = new SelectList(db.TOYs, "MaToy", "TenToy", cHITIETDONHANG.MaToy);
            ViewBag.IdDonHang = new SelectList(db.DONHANGs, "IdDonHang", "TrangThai", cHITIETDONHANG.IdDonHang);
            return View(cHITIETDONHANG);
        }

        // GET: Admin/CHITIETDONHANGs/Edit/5
        public ActionResult Edit(string idDonHang, string maToy)
        {
            var ct = db.CHITIETDONHANGs.FirstOrDefault(c => c.IdDonHang == idDonHang && c.MaToy == maToy);
            if (ct == null)
            {
                return HttpNotFound();
            }

            var banh = db.TOYs.FirstOrDefault(b => b.MaToy == maToy);
            ViewBag.TenToy = banh != null ? banh.TenToy : "";

            return View(ct);
        }

        // POST: Admin/CHITIETDONHANGs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "SoLuong,ThanhTien,TenToy,DonGia,IdDonHang,MaToy")] CHITIETDONHANG cHITIETDONHANG)
        {
            if (ModelState.IsValid)
            {
                db.Entry(cHITIETDONHANG).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MaToy = new SelectList(db.TOYs, "MaToy", "TenToy", cHITIETDONHANG.MaToy);
            ViewBag.IdDonHang = new SelectList(db.DONHANGs, "IdDonHang", "TrangThai", cHITIETDONHANG.IdDonHang);
            return View(cHITIETDONHANG);
        }

        // GET: Admin/CHITIETDONHANGs/Delete/5
        public ActionResult Delete(string idDonHang, string maToy)
        {
            if (idDonHang == null || maToy == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var ct = db.CHITIETDONHANGs.FirstOrDefault(c => c.IdDonHang == idDonHang && c.MaToy == maToy);
            if (ct == null)
            {
                return HttpNotFound();
            }

            return View(ct);
        }

        // POST: Admin/CHITIETDONHANGs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string idDonHang, string maToy)
        {
            var ct = db.CHITIETDONHANGs.FirstOrDefault(c => c.IdDonHang == idDonHang && c.MaToy == maToy);
            db.CHITIETDONHANGs.Remove(ct);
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
