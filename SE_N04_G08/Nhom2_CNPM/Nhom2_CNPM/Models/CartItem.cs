using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nhom2_CNPM.Models
{
    public class CartItem
    {
        DBToyEntities db = new DBToyEntities();
        public string ProductID { get; set; }
        public string NamePro { get; set; }
        public string ImagePro { get; set; }
        public decimal Price { get; set; }
        public int Number { get; set; }
        //Tính FinalPrice = Price * Number
        public decimal FinalPrice()
        {
            return Number * Price;
        }
        public CartItem(string ProductID)
        {
            this.ProductID = ProductID;
            var productDB = db.TOYs.Single(s => s.MaToy ==
            this.ProductID);
            this.NamePro = productDB.TenToy;
            this.ImagePro = productDB.HinhAnh;
            if (productDB.KHUYENMAI != null)
            {
                decimal giam = (decimal)productDB.GiaGoc * (decimal)productDB.KHUYENMAI.PhanTramGiam / 100;
                this.Price = (decimal)productDB.GiaGoc - giam;
            }
            else
            {
                this.Price = (decimal)productDB.GiaGoc;
            }
            this.Price = Math.Round(this.Price, 0);
            this.Number = 1;
        }
    }
}