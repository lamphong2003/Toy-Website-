using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Nhom2_CNPM.Models;

namespace Nhom2_CNPM.Areas.Admin.Controllers
{
    public class DONHANGsController : Controller
    {
        private DBToyEntities db = new DBToyEntities();

        // GET: Admin/DONHANGs
        public ActionResult Index()
        {
            var dONHANGs = db.DONHANGs.Include(d => d.KHACHHANG).Include(d => d.NHANVIEN).Include(d => d.VANCHUYEN);
            return View(dONHANGs.ToList());
        }

        // GET: Admin/DONHANGs/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DONHANG dONHANG = db.DONHANGs.Find(id);
            if (dONHANG == null)
            {
                return HttpNotFound();
            }
            return View(dONHANG);
        }

        // GET: Admin/DONHANGs/Create
        public ActionResult Create()
        {
            ViewBag.idKhachHang = new SelectList(db.KHACHHANGs, "idKhachHang", "Ten");
            ViewBag.idNV = new SelectList(db.NHANVIENs, "idNV", "TenNV");
            ViewBag.MaVanChuyen = new SelectList(db.VANCHUYENs, "MaVanChuyen", "TrangThai");
            return View();
        }

        // POST: Admin/DONHANGs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdDonHang,TrangThai,NgayDat,tongSL,TongTien,MaVanChuyen,idKhachHang,idNV,LyDoHuy")] DONHANG dONHANG)
        {
            if (ModelState.IsValid)
            {
                db.DONHANGs.Add(dONHANG);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.idKhachHang = new SelectList(db.KHACHHANGs, "idKhachHang", "Ten", dONHANG.idKhachHang);
            ViewBag.idNV = new SelectList(db.NHANVIENs, "idNV", "TenNV", dONHANG.idNV);
            ViewBag.MaVanChuyen = new SelectList(db.VANCHUYENs, "MaVanChuyen", "TrangThai", dONHANG.MaVanChuyen);
            return View(dONHANG);
        }

        // GET: Admin/DONHANGs/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DONHANG dONHANG = db.DONHANGs.Find(id);
            if (dONHANG == null)
            {
                return HttpNotFound();
            }
            ViewBag.idKhachHang = new SelectList(db.KHACHHANGs, "idKhachHang", "Ten", dONHANG.idKhachHang);
            ViewBag.idNV = new SelectList(db.NHANVIENs, "idNV", "TenNV", dONHANG.idNV);
            ViewBag.MaVanChuyen = new SelectList(db.VANCHUYENs, "MaVanChuyen", "TrangThai", dONHANG.MaVanChuyen);
            return View(dONHANG);
        }

        // POST: Admin/DONHANGs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdDonHang,TrangThai,NgayDat,tongSL,TongTien,MaVanChuyen,idKhachHang,idNV,LyDoHuy")] DONHANG dONHANG)
        {
            if (ModelState.IsValid)
            {
                db.Entry(dONHANG).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.idKhachHang = new SelectList(db.KHACHHANGs, "idKhachHang", "Ten", dONHANG.idKhachHang);
            ViewBag.idNV = new SelectList(db.NHANVIENs, "idNV", "TenNV", dONHANG.idNV);
            ViewBag.MaVanChuyen = new SelectList(db.VANCHUYENs, "MaVanChuyen", "TrangThai", dONHANG.MaVanChuyen);
            return View(dONHANG);
        }

        // GET: Admin/DONHANGs/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DONHANG dONHANG = db.DONHANGs.Find(id);
            if (dONHANG == null)
            {
                return HttpNotFound();
            }
            return View(dONHANG);
        }

        // POST: Admin/DONHANGs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            DONHANG dONHANG = db.DONHANGs.Find(id);
            db.DONHANGs.Remove(dONHANG);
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
        public ActionResult HoaDon(string idDonHang)
        {
            var donHang = db.DONHANGs
                .Include(d => d.KHACHHANG)
                .Include(d => d.NHANVIEN)
                .Include(d => d.VANCHUYEN)
                .Include(d => d.CHITIETDONHANGs)
                .FirstOrDefault(d => d.IdDonHang == idDonHang);

            if (donHang == null)
            {
                ViewBag.Error = "Không tìm thấy đơn hàng!";
                return View();
            }
            var chiTiet = donHang.CHITIETDONHANGs.ToList();
            return View(new HoaDonViewModel
            {
                DonHang = donHang,
                ChiTietDonHang = chiTiet
            });
        }
        public ActionResult XuatPDF(string idDonHang)
        {
            var donHang = db.DONHANGs.Find(idDonHang);
            var chiTiet = db.CHITIETDONHANGs.Where(ct => ct.IdDonHang == idDonHang).ToList();

            // Tạo document PDF
            MemoryStream workStream = new MemoryStream();
            Document document = new Document();
            PdfWriter.GetInstance(document, workStream).CloseStream = false;
            document.Open();

            string fontPath = Server.MapPath("~/fonts/DejaVuSans.ttf");
            BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            Font fontTitle = new Font(baseFont, 18, Font.BOLD, BaseColor.BLUE);
            Font fontSection = new Font(baseFont, 12, Font.BOLD, BaseColor.BLACK);
            Font fontNormal = new Font(baseFont, 12, Font.NORMAL, BaseColor.BLACK);
            Font fontThanks = new Font(baseFont, 12, Font.ITALIC, BaseColor.GRAY);

            Paragraph title = new Paragraph("HÓA ĐƠN THANH TOÁN", fontTitle);
            title.Alignment = Element.ALIGN_CENTER;
            document.Add(title);
            document.Add(new Paragraph(" ", fontNormal));

            document.Add(new Paragraph($"Mã đơn hàng: {donHang.IdDonHang}", fontNormal));
            document.Add(new Paragraph($"Tên khách hàng: {donHang.KHACHHANG.Ten}", fontNormal));
            document.Add(new Paragraph($"Trạng thái: {donHang.TrangThai}", fontNormal));
            document.Add(new Paragraph($"Ngày đặt: {donHang.NgayDat:dd/MM/yyyy}", fontNormal));
            document.Add(new Paragraph($"Tổng số lượng: {donHang.tongSL}", fontNormal));
            document.Add(new Paragraph($"Tổng tiền: {donHang.TongTien:N0} VND", fontNormal));
            document.Add(new Paragraph($"Mã vận chuyển: {donHang.MaVanChuyen}", fontNormal));
            document.Add(new Paragraph(" ", fontNormal));

            document.Add(new Paragraph("Chi tiết sản phẩm:", fontSection));
            document.Add(new Paragraph(" ", fontNormal));

            int stt = 1;
            foreach (var item in chiTiet)
            {
                document.Add(new Paragraph(
                    $"{stt}. Tên toy: {item.TenToy} | Số lượng: {item.SoLuong} | Đơn giá: {item.DonGia:N0} VND | Thành tiền: {item.ThanhTien:N0} VND",
                    fontNormal
                ));
                stt++;
            }

            document.Add(new Paragraph(" ", fontNormal));
            document.Add(new Paragraph("Cảm ơn quý khách đã mua hàng!", fontThanks));
            document.Close();

            // Trả về file PDF
            workStream.Position = 0;
            return File(workStream, "application/pdf", "HoaDon.pdf");
        }
    }
}
