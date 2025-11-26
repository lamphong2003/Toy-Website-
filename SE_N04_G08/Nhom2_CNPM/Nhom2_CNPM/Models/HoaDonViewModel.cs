using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nhom2_CNPM.Models
{
    public class HoaDonViewModel
    {
        public DONHANG DonHang { get; set; }
        public List<CHITIETDONHANG> ChiTietDonHang { get; set; }
    }
}