using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models.ViewModel
{
    public class HomeVM
    {
        public string SearchTerm { get; set; }
        public int? CategoryID { get; set; }

        public IEnumerable<Category> Categories { get; set; }

        // Top 10 sản phẩm được mua nhiều nhất (sau khi áp dụng search/filter)
        public IEnumerable<Product> FeaturedProducts { get; set; }

        // 20 sản phẩm ít người mua nhất (phân trang 6 sp/trang)
        public IPagedList<Product> ProductList { get; set; }

    }
}