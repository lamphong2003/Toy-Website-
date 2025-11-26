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
    public class VANCHUYENsController : Controller
    {
        private DBToyEntities db = new DBToyEntities();

        // GET: Admin/VANCHUYENs
        public ActionResult Index()
        {
            return View(db.VANCHUYENs.ToList());
        }

        // GET: Admin/VANCHUYENs/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            VANCHUYEN vANCHUYEN = db.VANCHUYENs.Find(id);
            if (vANCHUYEN == null)
            {
                return HttpNotFound();
            }
            return View(vANCHUYEN);
        }

        // GET: Admin/VANCHUYENs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/VANCHUYENs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "TrangThai,MaVanChuyen,TenDonVi,PhiVanChuyen,ThoiGianGiao")] VANCHUYEN vANCHUYEN)
        {
            if (ModelState.IsValid)
            {
                db.VANCHUYENs.Add(vANCHUYEN);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(vANCHUYEN);
        }

        // GET: Admin/VANCHUYENs/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            VANCHUYEN vANCHUYEN = db.VANCHUYENs.Find(id);
            if (vANCHUYEN == null)
            {
                return HttpNotFound();
            }
            return View(vANCHUYEN);
        }

        // POST: Admin/VANCHUYENs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "TrangThai,MaVanChuyen,TenDonVi,PhiVanChuyen,ThoiGianGiao")] VANCHUYEN vANCHUYEN)
        {
            if (ModelState.IsValid)
            {
                db.Entry(vANCHUYEN).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(vANCHUYEN);
        }

        // GET: Admin/VANCHUYENs/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            VANCHUYEN vANCHUYEN = db.VANCHUYENs.Find(id);
            if (vANCHUYEN == null)
            {
                return HttpNotFound();
            }
            return View(vANCHUYEN);
        }

        // POST: Admin/VANCHUYENs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            VANCHUYEN vANCHUYEN = db.VANCHUYENs.Find(id);
            db.VANCHUYENs.Remove(vANCHUYEN);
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
