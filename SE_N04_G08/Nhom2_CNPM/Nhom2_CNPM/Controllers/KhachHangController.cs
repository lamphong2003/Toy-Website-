using Nhom2_CNPM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace Nhom2_CNPM.Controllers
{
    public class KhachHangController : Controller
    {
        DBToyEntities db = new DBToyEntities();

        // ---------------- Đăng Nhập ----------------
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangNhap(KHACHHANG model)
        {
            var kh = db.KHACHHANGs.FirstOrDefault(k => k.email == model.email && k.Password == model.Password);
            if (kh != null)
            {
                Session["TenKhach"] = kh.Ten;
                Session["TaiKhoan"] = kh;
                Session["idKhachHang"] = kh.idKhachHang;
                return RedirectToAction("Home", "Home");
            }

            ViewBag.Error = "Email hoặc mật khẩu không đúng!";
            return View(model);
        }

        // ---------------- Đăng Ký ----------------
        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangKy(KHACHHANG model)
        {
            // Trim dữ liệu
            model.email = model.email?.Trim();
            model.Password = model.Password?.Trim();
            model.Ten = model.Ten?.Trim();
            model.DiaChi = model.DiaChi?.Trim();

            // Kiểm tra model có hợp lệ không
            if (!ModelState.IsValid)
                return View(model);

            // Kiểm tra email đã tồn tại
            if (db.KHACHHANGs.Any(k => k.email == model.email))
            {
                ViewBag.Error = "Email đã tồn tại";
                return View(model);
            }

            // Kiểm tra trường bắt buộc
            if (string.IsNullOrWhiteSpace(model.Ten) || string.IsNullOrWhiteSpace(model.DiaChi))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ Họ tên và Địa chỉ.";
                return View(model);
            }

            // Kiểm tra độ dài
            if (model.email.Length > 30)
            {
                ViewBag.Error = "Email không được dài quá 30 ký tự.";
                return View(model);
            }
            if (model.Password.Length > 20)
            {
                ViewBag.Error = "Mật khẩu không được dài quá 20 ký tự.";
                return View(model);
            }
            if (model.Ten.Length > 30)
            {
                ViewBag.Error = "Tên không được dài quá 30 ký tự.";
                return View(model);
            }
            if (model.DiaChi.Length > 50)
            {
                ViewBag.Error = "Địa chỉ không được dài quá 50 ký tự.";
                return View(model);
            }

            // Kiểm tra mật khẩu mạnh
            if (!Regex.IsMatch(model.Password ?? "", @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$"))
            {
                ViewBag.Error = "Mật khẩu phải có ít nhất 6 ký tự, bao gồm chữ hoa, chữ thường và số.";
                return View(model);
            }

            // Sinh mã khách hàng mới
            model.idKhachHang = TaoMaKhachHangMoi();

            try
            {
                db.KHACHHANGs.Add(model);
                db.SaveChanges();
                TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("DangNhap");
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                var inner = ex.InnerException?.InnerException?.Message;
                System.Diagnostics.Debug.WriteLine("Lỗi DB: " + inner);

                ViewBag.Error = "Có lỗi xảy ra khi lưu dữ liệu: " + (inner ?? "Không rõ nguyên nhân.");
                return View(model);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi khác: " + ex.Message);
                ViewBag.Error = "Đã xảy ra lỗi không mong muốn. Vui lòng thử lại.";
                return View(model);
            }
        }

        // ---------------- Trang Chào ----------------
        public ActionResult TrangChao()
        {
            if (Session["TenKhach"] == null)
                return RedirectToAction("DangNhap");

            ViewBag.TenKhach = Session["TenKhach"];
            return View();
        }

        // ---------------- Đăng Xuất ----------------
        public ActionResult DangXuat()
        {
            Session.Clear();
            return RedirectToAction("Home", "Home");
        }

        // ---------------- Tạo Mã KH tự động ----------------
        private string TaoMaKhachHangMoi()
        {
            var ids = db.KHACHHANGs
                .Select(k => k.idKhachHang)
                .Where(id => id.StartsWith("KHACH"))
                .AsEnumerable() // Chuyển sang LINQ to Objects
                .Select(id =>
                {
                    int num;
                    return int.TryParse(id.Substring(5), out num) ? num : 0;
                })
                .DefaultIfEmpty(0)
                .Max();

            int so = ids + 1;
            return "KHACH" + so.ToString("D5"); // Định dạng 5 chữ số
        }

        // ---------------- Quên mật khẩu ----------------
        public ActionResult QuenMatKhau()
        {
            return View();
        }

        [HttpPost]
        public ActionResult QuenMatKhau(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Vui lòng nhập email.";
                return View();
            }

            var kh = db.KHACHHANGs.FirstOrDefault(k => k.email == email.Trim());
            if (kh == null)
            {
                ViewBag.Error = "Email không tồn tại trong hệ thống.";
                return View();
            }

            // Lưu email tạm để sử dụng ở bước đặt lại mật khẩu
            TempData["EmailReset"] = kh.email;
            return RedirectToAction("DatLaiMatKhau");
        }

        // ---------------- Đặt lại mật khẩu ----------------
        public ActionResult DatLaiMatKhau()
        {
            if (TempData["EmailReset"] == null)
                return RedirectToAction("QuenMatKhau");

            ViewBag.Email = TempData["EmailReset"].ToString();
            TempData.Keep("EmailReset");
            return View();
        }

        [HttpPost]
        public ActionResult DatLaiMatKhau(string newPassword, string confirmPassword)
        {
            if (TempData["EmailReset"] == null)
                return RedirectToAction("QuenMatKhau");

            string email = TempData["EmailReset"].ToString();

            if (string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ mật khẩu.";
                ViewBag.Email = email;
                TempData.Keep("EmailReset");
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                ViewBag.Email = email;
                TempData.Keep("EmailReset");
                return View();
            }

            // Kiểm tra điều kiện mật khẩu mạnh
            if (!Regex.IsMatch(newPassword, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$"))
            {
                ViewBag.Error = "Mật khẩu phải có ít nhất 6 ký tự, bao gồm chữ hoa, chữ thường và số.";
                ViewBag.Email = email;
                TempData.Keep("EmailReset");
                return View();
            }

            var kh = db.KHACHHANGs.FirstOrDefault(k => k.email == email);
            if (kh == null)
            {
                ViewBag.Error = "Không tìm thấy tài khoản.";
                return RedirectToAction("QuenMatKhau");
            }

            kh.Password = newPassword; // (sau này nên mã hóa)
            db.SaveChanges();

            TempData.Remove("EmailReset");
            TempData["Success"] = "Đặt lại mật khẩu thành công! Vui lòng đăng nhập.";
            return RedirectToAction("DangNhap");
        }
    }
}