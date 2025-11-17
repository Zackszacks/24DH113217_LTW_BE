using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using System.Data.Entity;
using WebApplication1.Models;
using WebApplication1.Models.ViewModel;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        private WebBanDTEntities2 db = new WebBanDTEntities2();

        public ActionResult CategoryMenu()
        {
            var categories = db.Categories.ToList();
            return PartialView("_CategoryMenu", categories);
        }
        // GET: /Product
        // Trang Product Category: tìm kiếm + lọc + phân trang
        public ActionResult Index(
            int? categoryID,
            string searchTerm,
            decimal? minPrice,
            decimal? maxPrice,
            string sortOrder,
            int? page)
        {
            var vm = new ProductSearchVM();
            vm.SearchTerm = searchTerm;
            vm.MinPrice = minPrice;
            vm.MaxPrice = maxPrice;
            vm.SortOrder = sortOrder;
            vm.CategoryID = categoryID;

            // Lấy danh mục cho dropdown filter
            ViewBag.CategoryList = new SelectList(db.Categories
                                                    .OrderBy(c => c.CategoryName)
                                                    .ToList(),
                                                  "categoryID",
                                                  "CategoryName",
                                                  categoryID);

            // Query sản phẩm: chỉ lấy sản phẩm còn hàng
            var products = db.Products
                             .Include(p => p.Category)
                             .Where(p => p.AvailableStock > 0);

            // Lọc theo Category
            if (categoryID.HasValue)
            {
                products = products.Where(p => p.CategoryID == categoryID.Value);
            }

            // Tìm kiếm theo tên
            if (!string.IsNullOrEmpty(searchTerm))
            {
                products = products.Where(p => p.ProductName.Contains(searchTerm));
            }

            // Lọc theo giá
            if (minPrice.HasValue)
            {
                products = products.Where(p => p.ProductPrice >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                products = products.Where(p => p.ProductPrice <= maxPrice.Value);
            }

            // Sắp xếp
            switch (sortOrder)
            {
                case "price_asc":
                    products = products.OrderBy(p => p.ProductPrice);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(p => p.ProductPrice);
                    break;
                case "name_desc":
                    products = products.OrderByDescending(p => p.ProductName);
                    break;
                default: // name_asc
                    products = products.OrderBy(p => p.ProductName);
                    break;
            }

            // Phân trang
            int pageNumber = page ?? 1;
            int pageSize = 9;   // 9 sp / trang

            vm.Products = products.ToPagedList(pageNumber, pageSize);

            return View(vm);
        }

        public ActionResult Details(int id, int? page)
        {
            var product = db.Products
                            .Include(p => p.Category)
                            .FirstOrDefault(p => p.ProductID == id);

            if (product == null)
                return HttpNotFound();

            // Số lượng đã bán
            int soldQty = db.OrderDetails
                            .Where(o => o.ProductID == id)
                            .Sum(o => (int?)o.Quantity) ?? 0;

            // Sản phẩm tương tự
            var similar = db.Products
                            .Where(p => p.CategoryID == product.CategoryID && p.ProductID != id)
                            .Take(10)
                            .ToList();

            // Top deals (bán chạy)
            var topDealsQuery = db.Products
                        .OrderByDescending(p => p.OrderDetails.Sum(od => (int?)od.Quantity) ?? 0);

            int pageSize = 3;
            int pageNumber = page ?? 1;

            var vm = new ProductDetailVM
            {
                Product = product,
                SoldQuantity = soldQty,
                SimilarProducts = similar,
                TopDeals = topDealsQuery.ToPagedList(pageNumber, pageSize),
                Quantity = 1
            };

            return View(vm);
        }



        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
