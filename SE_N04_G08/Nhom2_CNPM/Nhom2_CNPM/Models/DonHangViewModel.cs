using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nhom2_CNPM.Models
{
    public class DonHangViewModel
    {
        public string IdDonHang { get; set; }
        public DateTime NgayDat { get; set; }
        public string TrangThai { get; set; }
        public decimal TongTien { get; set; }

        // Danh sách chi tiết đơn hàng tương ứng với đơn hàng này
        public List<ChiTietDonHangViewModel> ChiTietDonHangs { get; set; }
    }

    public class ChiTietDonHangViewModel
    {
        public string TenToy { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
    }
}