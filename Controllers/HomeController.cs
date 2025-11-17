using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using WebApplication1.Models.ViewModel;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private WebBanDTEntities2 db = new WebBanDTEntities2();

        public ActionResult Index(string searchTerm, int? categoryId, int? page)
        {
            var vm = new HomeVM
            {
                SearchTerm = searchTerm,
                CategoryID = categoryId
            };

            // Menu Category
            vm.Categories = db.Categories.OrderBy(c => c.CategoryName).ToList();

            // Query sản phẩm còn hàng
            var query = db.Products
                          .Include(p => p.Category)
                          .Where(p => p.AvailableStock > 0)
                          .AsQueryable();

            // Lọc theo Category
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryID == categoryId.Value);
            }

            // Tìm kiếm theo tên / mô tả / tên category
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(p =>
                    p.ProductName.Contains(searchTerm) ||
                    p.ProductDetail.Contains(searchTerm) ||
                    p.Category.CategoryName.Contains(searchTerm));
            }

            // Tính số lần mua (sum Quantity trong OrderDetail)
            var ranked = query
                .Select(p => new
                {
                    Product = p,
                    PurchaseCount = p.OrderDetails
                                     .Select(od => (int?)od.Quantity)
                                     .Sum() ?? 0
                })
                .ToList(); // đưa về RAM 1 lần để dùng cho cả 2 phần

            // Top 10: sản phẩm được mua nhiều nhất (featured)
            vm.FeaturedProducts = ranked
                .OrderByDescending(x => x.PurchaseCount)
                .Take(10)
                .Select(x => x.Product)
                .ToList();

            // 20 sản phẩm ít người mua nhất
            var leastBought = ranked
                .OrderBy(x => x.PurchaseCount)
                .Take(20)
                .Select(x => x.Product);

            // Phân trang 6 sp/trang
            int pageSize = 6;
            int pageNumber = page ?? 1;
            vm.ProductList = leastBought.ToPagedList(pageNumber, pageSize);

            return View(vm);
        }
    }
}