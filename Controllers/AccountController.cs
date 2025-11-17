using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using WebApplication1.Models;
using WebApplication1.Models.ViewModel;

namespace WebApplication1.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        private WebBanDTEntities2 db = new WebBanDTEntities2();

        // ================================
        // GET: Account/Register
        // Hiển thị form đăng ký
        // ================================
        public ActionResult Register()
        {
            return View();
        }

        // ================================
        // POST: Account/Register
        // Nhận dữ liệu từ form Register
        // ================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterVM model)
        {
            // Kiểm tra validation
            if (ModelState.IsValid)
            {
                // 1) Kiểm tra username đã tồn tại chưa
                var existingUser = db.UserAccounts.SingleOrDefault(u => u.Username == model.Username);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập này đã tồn tại!");
                    return View(model);
                }

                // 2) Tạo bản ghi User mới
                var user = new UserAccount
                {
                    Username = model.Username,
                    PasswordEncrypted = model.Password,  // ❗ Gợi ý: bạn nên mã hóa mật khẩu
                    UserRole = "Customer",
                    RegisteredAt = DateTime.Now
                };
                db.UserAccounts.Add(user);

                // 3) Tạo bản ghi Customer mới
                var customer = new Customer
                {
                    CustomerName = model.CustomerName,
                    CustomerPhone = model.CustomerPhone,
                    CustomerEmail = model.CustomerEmail,
                    CustomerAddress = model.CustomerAddress,
                    Username = model.Username
                };
                db.Customers.Add(customer);

                // 4) Lưu vào DB
                db.SaveChanges();

                // 5) Chuyển hướng sang đăng nhập
                return RedirectToAction("Login", "Account");
            }

            // Nếu model không hợp lệ thì trở lại view
            return View(model);
        }

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVM model)
        {
            if (ModelState.IsValid)
            {
                var user = db.UserAccounts.SingleOrDefault(u =>
                       u.Username == model.Username
                    && u.PasswordEncrypted == model.Password
                    && u.UserRole == "Customer");

                if (user != null)
                {
                    // Lưu session
                    Session["Username"] = user.Username;
                    Session["UserRole"] = user.UserRole;

                    FormsAuthentication.SetAuthCookie(user.Username, false);

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                }
            }
            return View(model);
        }

        // ========================
        // LOGOUT
        // ========================
        public ActionResult Logout()
        {
            Session.Clear();
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Home");
        }

    }
}
