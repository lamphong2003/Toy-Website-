using Nhom2_CNPM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nhom2_CNPM.Areas.Admin.Controllers
{
    public class ThongkeController : Controller
    {
        private DBToyEntities db = new DBToyEntities();

        public ActionResult Index(DateTime? TuNgay, DateTime? DenNgay)
        {
            var model = new ThongKeViewModel
            {
                TuNgay = TuNgay,
                DenNgay = DenNgay
            };

            // Lọc đơn hàng theo trạng thái và ngày
            var donHangs = db.DONHANGs.Where(d => d.TrangThai == "Hoàn tất");

            if (TuNgay.HasValue)
                donHangs = donHangs.Where(d => d.NgayDat >= TuNgay.Value);

            if (DenNgay.HasValue)
                donHangs = donHangs.Where(d => d.NgayDat <= DenNgay.Value);

            // Tổng doanh thu
            model.TongDoanhThu = donHangs.Sum(d => (decimal?)d.TongTien) ?? 0;

            // Tổng số đơn hàng
            model.SoDonHang = donHangs.Count();

            // Tổng số lượng bánh bán được (từ các đơn hàng đã lọc)
            model.SoLuongDoChoiBanDuoc = donHangs
                .SelectMany(d => d.CHITIETDONHANGs)
                .Sum(c => (int?)c.SoLuong) ?? 0;

            // Doanh thu theo ngày (7 ngày gần nhất trong phạm vi lọc)
            model.DoanhThuTheoNgays = donHangs
                .GroupBy(d => d.NgayDat)
                .Select(g => new DoanhThuTheoNgay
                {
                    Ngay = g.Key,
                    TongTien = g.Sum(d => d.TongTien) ?? 0
                })
                .OrderByDescending(x => x.Ngay)
                .Take(7)
                .ToList();

            // Top 5 bánh bán chạy (tính từ các đơn hàng đã lọc)
            var donHangIds = donHangs.Select(d => d.IdDonHang).ToList();

            var topBanh = db.CHITIETDONHANGs
                .Where(ct => donHangIds.Contains(ct.IdDonHang))
                .GroupBy(ct => ct.TenToy)
                .Select(g => new
                {
                    TenToy = g.Key,
                    SoLuong = g.Sum(ct => ct.SoLuong)
                })
                .OrderByDescending(x => x.SoLuong)
                .Take(5)
                .ToList();

            model.TopToyBanChays = topBanh
                .Select(x => new TopToyBanChay
                {
                    TenToy = x.TenToy,
                    SoLuong = x.SoLuong
                })
                .ToList();

            // Doanh thu theo tháng
            model.DoanhThuTheoThangs = donHangs
                .GroupBy(d => new { d.NgayDat.Month, d.NgayDat.Year })
                .Select(g => new DoanhThuTheoThang
                {
                    Thang = g.Key.Month,
                    Nam = g.Key.Year,
                    TongTien = g.Sum(d => d.TongTien) ?? 0
                })
                .OrderBy(x => x.Nam).ThenBy(x => x.Thang)
                .ToList();
            // ✅ Thống kê đơn huỷ
            var donHuy = db.DONHANGs.Where(d => d.TrangThai == "Đã hủy");

            if (TuNgay.HasValue)
                donHuy = donHuy.Where(d => d.NgayDat >= TuNgay.Value);
            if (DenNgay.HasValue)
                donHuy = donHuy.Where(d => d.NgayDat <= DenNgay.Value);

            var donHuyList = donHuy.ToList();

            model.DonHuyTheoLyDos = donHuyList
    .GroupBy(d =>
    {
        var lyDo = (d.LyDoHuy ?? "").Trim();
        return string.IsNullOrWhiteSpace(lyDo) ? "Không rõ lý do" : lyDo;
    })

                .Select(g => new DonHuyTheoLyDo
                {
                    LyDo = g.Key,
                    SoLuong = g.Count()
                })
                .ToList();

            model.SoDonHangBiHuy = donHuyList.Count;
            return View(model);
        }
        // Thêm action để lưu lý do huỷ từ khách hàng
        [HttpPost]
        public ActionResult HuyDon(string IdDonHang, string LyDoHuy, string LyDoHuyKhac)
        {
            var don = db.DONHANGs.Find(IdDonHang);
            if (don == null) return HttpNotFound();

            // Nếu chọn "Khác", lấy lý do từ ô nhập
            don.LyDoHuy = LyDoHuy == "Khác"
                ? (string.IsNullOrWhiteSpace(LyDoHuyKhac) ? "Không rõ lý do" : LyDoHuyKhac.Trim())
                : LyDoHuy;

            don.TrangThai = "Đã hủy";
            db.SaveChanges();

            TempData["Message"] = "Đã cập nhật lý do huỷ đơn hàng.";
            return RedirectToAction("Index");
        }
    }
}