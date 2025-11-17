using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using WebApplication1.Models.ViewModel;

namespace WebApplication1.Controllers
{
    public class CartController : Controller
    {
        // GET: Cart
        private WebBanDTEntities2 db = new WebBanDTEntities2();

        // Lấy dịch vụ giỏ hàng (lưu session)
        private CartService GetCartService()
        {
            return new CartService(Session);
        }

        // ================================
        // HIỂN THỊ GIỎ HÀNG
        // ================================
        public ActionResult Index()
        {
            var cart = GetCartService().GetCart();
            return View(cart);
        }

        // ================================
        // THÊM SẢN PHẨM VÀO GIỎ
        // ================================
        public ActionResult AddToCart(int productId, int quantity = 1)
        {
            var product = db.Products.Find(productId);

            if (product != null)
            {
                var cartService = GetCartService();

                cartService.GetCart().AddItem(
                    product.ProductID,
                    product.ProductImage,
                    product.ProductName,
                    product.ProductPrice,
                    quantity                 
                );
            }

            return RedirectToAction("Index");
        }

        // ================================
        // XÓA 1 SẢN PHẨM KHỎI GIỎ
        // ================================
        public ActionResult RemoveFromCart(int id)
        {
            var cartService = GetCartService();
            cartService.GetCart().RemoveItem(id);

            return RedirectToAction("Index");
        }

        // ================================
        // LÀM RỖNG GIỎ HÀNG
        // ================================
        public ActionResult ClearCart()
        {
            GetCartService().GetCart().Clear();
            return RedirectToAction("Index");
        }

        // ================================
        // CẬP NHẬT SỐ LƯỢNG
        // ================================
        [HttpPost]
        public ActionResult UpdateQuantity(int id, int quantity)
        {
            var cartService = GetCartService();
            cartService.GetCart().UpdateQuantity(id, quantity);

            return RedirectToAction("Index");
        }

        public ActionResult Checkout()
        {
            if (Session["Username"] == null)
                return RedirectToAction("Login", "Account");

            string username = Session["Username"].ToString();

            // Lấy khách hàng theo username
            var customer = db.Customers.SingleOrDefault(c => c.Username == username);
            if (customer == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin khách hàng.";
                return RedirectToAction("Index", "Home");
            }

            // Lấy giỏ hàng chưa thanh toán + kèm CartItems & Product
            var cart = db.Carts
                .Include("CartItems.Product")   // 🔴 sửa dòng này, bỏ lambda
                .FirstOrDefault(c => c.CustomerID == customer.CustomerID
                                  && c.IsOrdered == false);

            if (cart == null || !cart.CartItems.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng rỗng!";
                return RedirectToAction("Index", "Home");
            }

            return View(cart);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CheckoutConfirm()
        {
            if (Session["Username"] == null)
                return RedirectToAction("Login", "Account");

            string username = Session["Username"].ToString();

            var customer = db.Customers.Single(c => c.Username == username);

            var cart = db.Carts
    .Include("CartItems.Product")
    .SingleOrDefault(c => c.CustomerID == customer.CustomerID && c.IsOrdered == false);


            if (cart == null || !cart.CartItems.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng trống!";
                return RedirectToAction("Index", "Home");
            }

            // Tạo đơn hàng
            var order = new Order
            {
                CustomerID = customer.CustomerID,
                OrderDate = DateTime.Now,
                TotalAmount = cart.CartItems.Sum(i => i.UnitPrice * i.Quantity),
                PaymentStatus = "Paid",
                ProcessingStatus = "New"
            };

            db.Orders.Add(order);
            db.SaveChanges();

            // Lưu chi tiết đơn hàng + trừ tồn kho
            foreach (var item in cart.CartItems)
            {
                db.OrderDetails.Add(new OrderDetail
                {
                    OrderID = order.OrderID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });

                // Trừ stock
                var p = db.Products.Find(item.ProductID);
                p.AvailableStock -= item.Quantity;
            }

            // đánh dấu cart đã thanh toán
            cart.IsOrdered = true;
            db.SaveChanges();

            return RedirectToAction("CheckoutSuccess", new { id = order.OrderID });
        }

        public ActionResult CheckoutSuccess(int id)
        {
            var order = db.Orders
                .Include("OrderDetails.Product")
                .SingleOrDefault(o => o.OrderID == id);

            if (order == null)
                return HttpNotFound();

            return View(order);
        }



    }
}
