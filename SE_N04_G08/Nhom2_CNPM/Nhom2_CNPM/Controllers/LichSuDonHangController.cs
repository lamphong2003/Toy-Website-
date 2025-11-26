using Nhom2_CNPM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nhom2_CNPM.Controllers
{
    public class LichSuDonHangController : Controller
    {
        private DBToyEntities db = new DBToyEntities();

        // GET: DonHang/LichSu
        public ActionResult LichSu()
        {
            // Kiểm tra đăng nhập
            string idKH = Session["idKhachHang"]?.ToString();
            if (string.IsNullOrEmpty(idKH))
            {
                return RedirectToAction("DangNhap", "KhachHang");
            }

            // Lấy danh sách đơn hàng kèm chi tiết đơn hàng
            var dsDonHang = db.DONHANGs
                .Where(dh => dh.idKhachHang == idKH)
                .OrderByDescending(dh => dh.NgayDat)
                .Select(dh => new DonHangViewModel
                {
                    IdDonHang = dh.IdDonHang,
                    NgayDat = dh.NgayDat,
                    TrangThai = dh.TrangThai,
                    TongTien = dh.TongTien ?? 0,

                    ChiTietDonHangs = dh.CHITIETDONHANGs.Select(ct => new ChiTietDonHangViewModel
                    {
                        TenToy = ct.TenToy,
                        SoLuong = ct.SoLuong,
                        DonGia = ct.DonGia,
                        ThanhTien = ct.ThanhTien
                    }).ToList()
                }).ToList();

            return View(dsDonHang);
        }
        [HttpPost]
        public ActionResult HuyDon(string idDonHang, string lyDoHuy)
        {
            var don = db.DONHANGs.FirstOrDefault(d => d.IdDonHang == idDonHang);
            if (don != null && don.TrangThai == "Chờ xử lý")
            {
                // Cập nhật trạng thái và lý do hủy
                don.TrangThai = "Đã hủy";
                don.LyDoHuy = lyDoHuy;
                db.SaveChanges();
            }

            return RedirectToAction("LichSu");
        }
    }
}