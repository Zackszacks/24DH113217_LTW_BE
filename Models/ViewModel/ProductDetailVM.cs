using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models.ViewModel
{
    public class ProductDetailVM
    {
        public Product Product { get; set; }          // sản phẩm chính
        public int SoldQuantity { get; set; }         // đã bán bao nhiêu

        public IEnumerable<Product> SimilarProducts { get; set; }  // sản phẩm cùng loại
        public IPagedList<Product> TopDeals { get; set; }          // top bán chạy

        public int Quantity { get; set; } = 1;        // số lượng chọn mua mặc định
    }
}