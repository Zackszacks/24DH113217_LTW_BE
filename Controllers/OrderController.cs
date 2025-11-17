using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class OrderController : Controller
    {
        private WebBanDTEntities2 db = new WebBanDTEntities2();
        public ActionResult OrderHistory()
        {
            if (Session["Username"] == null)
                return RedirectToAction("Login", "Account");

            string username = Session["Username"].ToString();
            var customer = db.Customers.Single(c => c.Username == username);

            var orders = db.Orders
                .Where(o => o.CustomerID == customer.CustomerID)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        public ActionResult OrderDetail(int id)
        {
            if (Session["Username"] == null)
                return RedirectToAction("Login", "Account");

            string username = Session["Username"].ToString();

            var order = db.Orders
                .Include("OrderDetails.Product")   // Load sản phẩm trong OrderDetail
                .Include("Customer")               // Load thông tin khách hàng
                .SingleOrDefault(o => o.OrderID == id);

            // Không cho xem đơn của người khác
            if (order == null || order.Customer.Username != username)
                return RedirectToAction("OrderHistory");

            return View(order);
        }


    }
}