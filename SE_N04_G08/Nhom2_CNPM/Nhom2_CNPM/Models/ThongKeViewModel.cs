using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nhom2_CNPM.Models
{
    public class ThongKeViewModel
    {
        public decimal TongDoanhThu { get; set; }
        public int SoDonHang { get; set; }
        public int SoLuongDoChoiBanDuoc { get; set; }
        public int SoDonHangBiHuy { get; set; }

        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }

        public List<DoanhThuTheoNgay> DoanhThuTheoNgays { get; set; }
        public List<TopToyBanChay> TopToyBanChays { get; set; }
        public List<DoanhThuTheoThang> DoanhThuTheoThangs { get; set; }
        public List<DonHuyTheoLyDo> DonHuyTheoLyDos { get; set; }
    }

    public class DoanhThuTheoNgay
    {
        public DateTime Ngay { get; set; }
        public decimal TongTien { get; set; }
    }

    public class DoanhThuTheoThang
    {
        public int Thang { get; set; }
        public int Nam { get; set; }
        public decimal TongTien { get; set; }
    }

    public class TopToyBanChay
    {
        public string TenToy { get; set; }
        public int SoLuong { get; set; }
    }

    public class DonHuyTheoLyDo
    {
        public string LyDo { get; set; }
        public int SoLuong { get; set; }
    }
}