using Nhom2_CNPM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nhom2_CNPM.Controllers
{
    public class CartController : Controller
    {
        // GET: Cart
        DBToyEntities database = new DBToyEntities();
        public ActionResult Index()
        {
            return View();
        }
        public List<CartItem> GetCart()
        {
            List<CartItem> myCart = Session["GioHang"] as
            List<CartItem>;
            //Nếu giỏ hàng chưa tồn tại thì tạo mới và đưa vào Session
            if (myCart == null)
            {
                myCart = new List<CartItem>();
                Session["GioHang"] = myCart;
            }
            return myCart;
        }
        public ActionResult AddToCart(string id)
        {
            //Lấy giỏ hàng hiện tại
            List<CartItem> myCart = GetCart();
            CartItem currentProduct = myCart.FirstOrDefault(p =>
            p.ProductID == id);
            if (currentProduct == null)
            {
                currentProduct = new CartItem(id);
                myCart.Add(currentProduct);
            }
            else
            {
                currentProduct.Number++; //Sản phẩm đã có trong giỏ thì tăng số lượng lên 1
            }
            return RedirectToAction("Home", "Home", new { ProductId = id });
        }
        private int GetTotalNumber()
        {
            int totalNumber = 0;
            List<CartItem> myCart = GetCart();
            if (myCart != null)
                totalNumber = myCart.Sum(sp => sp.Number);
            return totalNumber;
        }
        private decimal GetTotalPrice()
        {
            decimal totalPrice = 0;
            List<CartItem> myCart = GetCart();
            if (myCart != null)
                totalPrice = myCart.Sum(sp => sp.FinalPrice());
            return totalPrice;
        }
        public ActionResult GetCartInfo()
        {
            List<CartItem> myCart = GetCart();
            //Nếu giỏ hàng trống thì trả về trang ban đầu
            if (myCart == null || myCart.Count == 0)
            {
                return RedirectToAction("Home", "Home");
            }
            ViewBag.TotalNumber = GetTotalNumber();
            ViewBag.TotalPrice = GetTotalPrice();
            return View(myCart); //Trả về View hiển thị thông tin giỏ hàng
        }
        public ActionResult CartPartial()
        {
            ViewBag.TotalNumber = GetTotalNumber();
            ViewBag.TotalPrice = GetTotalPrice();
            return PartialView();
        }
        public ActionResult DeleteCartItem(string id)
        {
            List<CartItem> myCart = GetCart();
            //Lấy sản phẩm trong giỏ hàng
            var currentProduct = myCart.FirstOrDefault(p => p.ProductID == id);
            if (currentProduct != null)
            {
                myCart.RemoveAll(p => p.ProductID == id);
                return RedirectToAction("GetCartInfo"); //Quay về trang giỏ hàng
            }
            if (myCart.Count == 0) //Quay về trang chủ nếu giỏ hàng không có gì
                return RedirectToAction("Home", "Home");
            return RedirectToAction("GetCartInfo"); //Quay về trang giỏ hàng
        }
        public ActionResult UpdateCartItem(string id, int Number)
        {
            List<CartItem> myCart = GetCart();
            //Lấy sản phẩm trong giỏ hàng
            var currentProduct = myCart.FirstOrDefault(p => p.ProductID == id);
            if (currentProduct != null)
            {
                //Cập nhật lại số lượng tương ứng
                //Lưu ý số lượng phải lớn hơn hoặc bằng 1
                currentProduct.Number = Number;
            }
            return RedirectToAction("GetCartInfo"); //Quay về trang giỏ hàng
        }
        public ActionResult ConfirmCart()
        {
            if (Session["TenKhach"] == null)
            {  //Chưa đăng nhập
                return RedirectToAction("DangNhap", "KhachHang");
            }
            List<CartItem> myCart = GetCart();
            if (myCart == null || myCart.Count == 0) //Chưa có giỏ hàng hoặc chưa có sp
                return RedirectToAction("Home", "Home");
            ViewBag.TotalNumber = GetTotalNumber();
            ViewBag.TotalPrice = GetTotalPrice();
            return View(myCart); //Trả về View xác nhận đặt hàng
        }
        [HttpPost]
        public ActionResult AgreeCart(string PaymentMethod)
        {
            KHACHHANG khach = Session["TaiKhoan"] as KHACHHANG;
            if (khach == null)
            {
                return RedirectToAction("DangNhap", "KhachHang");
            }

            List<CartItem> myCart = GetCart();
            if (myCart == null || myCart.Count == 0)
            {
                return RedirectToAction("GetCartInfo");
            }

            try
            {
                // Tạo mã đơn hàng
                string lastId = database.DONHANGs
                    .OrderByDescending(d => d.IdDonHang)
                    .Select(d => d.IdDonHang)
                    .FirstOrDefault();

                int nextNumber = 1;
                if (!string.IsNullOrEmpty(lastId) && lastId.Length >= 10) // "HOADON" + 4 số = 10 ký tự
                {
                    string numberPart = lastId.Substring(6); // Cắt bỏ "HOADON"
                    int.TryParse(numberPart, out nextNumber);
                    nextNumber++;
                }

                string newId = "HOADON" + nextNumber.ToString("D4"); // Ví dụ: HOADON0001
                // 🟢 Tạo đơn hàng
                DONHANG DonHang = new DONHANG
                {
                    IdDonHang = newId,
                    idKhachHang = khach.idKhachHang,
                    NgayDat = DateTime.Now,
                    TrangThai = "Chờ xử lý",
                };

                database.DONHANGs.Add(DonHang);
                database.SaveChanges();

                // Thêm chi tiết đơn hàng
                foreach (var product in myCart)
                {
                    var banh = database.TOYs.FirstOrDefault(b => b.TenToy == product.NamePro);
                    CHITIETDONHANG chitiet = new CHITIETDONHANG
                    {
                        IdDonHang = newId,
                        TenToy = product.NamePro,
                        MaToy = banh.MaToy,
                        SoLuong = product.Number,
                        DonGia = (decimal)product.Price,
                        ThanhTien = product.Number * (decimal)product.Price,
                    };
                    database.CHITIETDONHANGs.Add(chitiet);
                }
                database.SaveChanges();
                decimal tongTien = database.CHITIETDONHANGs
                .Where(ct => ct.IdDonHang == newId)
                .Sum(ct => (decimal?)ct.ThanhTien) ?? 0;

                int tongSoLuong = database.CHITIETDONHANGs
                .Where(ct => ct.IdDonHang == newId)
                .Sum(ct => (int?)ct.SoLuong) ?? 0;

                var donhang = database.DONHANGs.FirstOrDefault(d => d.IdDonHang == newId);
                if (donhang != null)
                {
                    donhang.TongTien = tongTien;
                    donhang.tongSL = tongSoLuong;
                    database.SaveChanges();
                }

                Session["GioHang"] = null;

                return RedirectToAction("Home", "Home");
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var errorMessages = new List<string>();
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        errorMessages.Add($"Lỗi ở '{validationError.PropertyName}': {validationError.ErrorMessage}");
                    }
                }

                ViewBag.ValidationErrors = errorMessages;
                ViewBag.TotalNumber = GetTotalNumber();
                ViewBag.TotalPrice = GetTotalPrice();
                return View("ConfirmCart", myCart);
            }
        }
    }
}