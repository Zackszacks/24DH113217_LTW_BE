using PagedList;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using WebApplication1.Models.ViewModel;

namespace WebApplication1.Areas.Admin.Controllers
{
    public class ProductsController : Controller
    {
        private WebBanDTEntities2 db = new WebBanDTEntities2();

        public ActionResult Index(string searchTerm, decimal? minPrice, decimal? maxPrice, string sortOrder, int? page)
        {
            var model = new ProductSearchVM();
            var products = db.Products.AsQueryable();

            // Tìm kiếm sản phẩm dựa trên từ khóa
            if (!string.IsNullOrEmpty(searchTerm))
            {
                model.SearchTerm = searchTerm;
                products = products.Where(p =>
                    p.ProductName.Contains(searchTerm) ||
                    p.ProductDetail.Contains(searchTerm) ||
                    p.Category.CategoryName.Contains(searchTerm));
            }

            // Tìm kiếm sản phẩm dựa trên giá tối thiểu
            if (minPrice.HasValue)
            {
                model.MinPrice = minPrice.Value;
                products = products.Where(p => p.ProductPrice >= minPrice.Value);
            }

            // Tìm kiếm sản phẩm dựa trên giá tối đa
            if (maxPrice.HasValue)
            {
                model.MaxPrice = maxPrice.Value;
                products = products.Where(p => p.ProductPrice <= maxPrice.Value);
            }

            // Áp dụng sắp xếp dựa trên lựa chọn của người dùng
            switch (sortOrder)
            {
                case "name_asc":
                    products = products.OrderBy(p => p.ProductName);
                    break;

                case "name_desc":
                    products = products.OrderByDescending(p => p.ProductName);
                    break;

                case "price_asc":
                    products = products.OrderBy(p => p.ProductPrice);
                    break;

                case "price_desc":
                    products = products.OrderByDescending(p => p.ProductPrice);
                    break;

                default:
                    // Mặc định sắp xếp theo tên
                    products = products.OrderBy(p => p.ProductName);
                    break;
            }

            model.SortOrder = sortOrder;

            // Đoạn code liên quan tới phân trang
            int pageNumber = page ?? 1; // Trang hiện tại (mặc định là 1 nếu null)
            int pageSize = 2;           // Số sản phẩm mỗi trang

            // Chuyển danh sách sang dạng phân trang
            model.Products = products.ToPagedList(pageNumber, pageSize);

            return View(model);
        }

        // GET: Admin/Products/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // GET: Admin/Products/Create
        public ActionResult Create()
        {
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName");
            return View();
        }

        // POST: Admin/Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProductID,CategoryID,ProductName,ProductPrice,ProductImage,ProductDetail,UploadImg,AvailableStock")]  Product product)
        {
            if (ModelState.IsValid)
            {
                // Xử lý ảnh
                

                // Nếu AvailableStock bị null → coi như 0
                product.AvailableStock = product.AvailableStock ?? 0;

                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }


        // GET: Admin/Products/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        // POST: Admin/Products/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProductID,CategoryID,ProductName,ProductPrice,ProductImage,ProductDetail,UploadImg,AvailableStock")]Product product)
        {
            if (ModelState.IsValid)
            {
                // Nếu có upload ảnh mới
                if (product.UploadImg != null)
                {
                    string filename = Path.GetFileName(product.UploadImg.FileName);
                    string folder = "/Content/images/";
                    product.ProductImage = folder + filename;
                    product.UploadImg.SaveAs(Server.MapPath(folder + filename));
                }

                // Nếu AvailableStock bị null → coi như 0
                product.AvailableStock = product.AvailableStock ?? 0;

                db.Entry(product).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }


        // GET: Admin/Products/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            // Kiểm tra số bản ghi liên quan để hiển thị cho admin trước khi xóa
            int orderDetailCount = 0;
            int cartItemCount = 0;

            try
            {
                orderDetailCount = db.OrderDetails.Count(od => od.ProductID == id);
            }
            catch
            {
                // nếu không có table OrderDetails trong context thì bỏ qua
            }

            try
            {
                cartItemCount = db.CartItems.Count(ci => ci.ProductID == id);
            }
            catch
            {
                // nếu không có table CartItems trong context thì bỏ qua
            }

            ViewBag.OrderDetailCount = orderDetailCount;
            ViewBag.CartItemCount = cartItemCount;

            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            // Kiểm tra ràng buộc liên quan trước khi xóa
            bool hasOrderDetail = false;
            bool hasCart = false;

            try
            {
                hasOrderDetail = db.OrderDetails.Any(od => od.ProductID == id);
            }
            catch
            {
                // nếu không có table OrderDetails, giữ false
            }

            try
            {
                hasCart = db.CartItems.Any(ci => ci.ProductID == id);
            }
            catch
            {
                // nếu không có table CartItems, giữ false
            }

            if (hasOrderDetail || hasCart)
            {
                // Trả về view Delete hiển thị lỗi kèm thông tin số bản ghi liên quan
                TempData["ErrorMessage"] = "Không thể xóa sản phẩm vì đang có dữ liệu liên quan.";
                return RedirectToAction("Delete", new { id = id });
            }

            // Nếu không có ràng buộc, tiến hành xóa an toàn
            try
            {
                // Xóa file ảnh trên server nếu cần (và nếu file tồn tại, tránh xóa ảnh mặc định/no-image)
                if (!string.IsNullOrEmpty(product.ProductImage))
                {
                    // Chuẩn hóa đường dẫn: nếu lưu dạng "/Content/images/xxx" hoặc "~/Content/images/xxx"
                    string imagePath = product.ProductImage;
                    if (imagePath.StartsWith("~"))
                        imagePath = imagePath.Substring(1);

                    // map đường dẫn tương đối sang vật lý
                    string physicalPath = Server.MapPath(imagePath);

                    // Kiểm tra tên file không phải file mặc định (ví dụ "/Content/images/no-image.png")
                    var defaultPaths = new[] { "/Content/images/no-image.png", "~/Content/images/no-image.png", "Content/images/no-image.png" };
                    bool isDefault = defaultPaths.Any(d => imagePath.IndexOf(d.Replace("~", ""), StringComparison.OrdinalIgnoreCase) >= 0);

                    if (System.IO.File.Exists(physicalPath) && !isDefault)
                    {
                        try
                        {
                            System.IO.File.Delete(physicalPath);
                        }
                        catch
                        {
                            // Nếu xóa file lỗi thì không rollback việc xóa DB, chỉ log/ignore
                        }
                    }
                }

                db.Products.Remove(product);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Xóa sản phẩm thành công.";
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException dbEx)
            {
                TempData["ErrorMessage"] = "Xóa thất bại do ràng buộc dữ liệu ở CSDL.";

                // Ghi log ra file để kiểm tra chi tiết
                System.Diagnostics.Debug.WriteLine("Delete Error: " + dbEx.InnerException?.Message);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Đã có lỗi xảy ra khi xóa sản phẩm. " + ex.Message;
            }

            return RedirectToAction("Index");
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
        public ActionResult Warehouse() //Action cho trang quản lý kho hàng
        {
            var products = db.Products.ToList();

            // Sản phẩm còn hàng (tồn kho)
            var inStock = products
                .Where(p => (p.AvailableStock ?? 0) > 0)
                .ToList();

            // Sản phẩm hết hàng (cần nhập)
            var outOfStock = products
                .Where(p => (p.AvailableStock ?? 0) <= 0)
                .ToList();

            var model = new WarehouseVM
            {
                InStock = inStock,
                OutOfStock = outOfStock
            };

            return View(model);
        }

    }
}
