using PagedList;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using WebApplication1.Models;

namespace WebApplication1.Areas.Admin.Controllers
{
    public class UserAccountsController : Controller
    {
        private WebBanDTEntities2 db = new WebBanDTEntities2();

        // GET: Admin/UserAccounts
        // GET: Admin/UserAccounts
        private readonly string[] RoleOptions = new[] { "Admin", "Customer" };

        public ActionResult Index(string searchTerm, int? page)
        {
            // Lưu lại từ khóa để hiển thị lại trên view
            ViewBag.CurrentFilter = searchTerm;

            // Chỉ lấy tài khoản Admin
            var users = db.UserAccounts
                          .Where(u => u.UserRole == "Admin")
                          .AsQueryable();

            // Tìm kiếm theo Username
            if (!string.IsNullOrEmpty(searchTerm))
            {
                users = users.Where(u => u.Username.Contains(searchTerm));
            }

            int pageNumber = page ?? 1;
            int pageSize = 10;

            var userList = users
                .OrderBy(u => u.Username)
                .ToPagedList(pageNumber, pageSize);

            return View(userList);
        }

        // GET: Admin/UserAccounts/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserAccount userAccount = db.UserAccounts.Find(id);
            if (userAccount == null)
            {
                return HttpNotFound();
            }
            return View(userAccount);
        }

        // GET: Admin/UserAccounts/Create
        public ActionResult Create()
        {
            ViewBag.RoleList = new SelectList(RoleOptions);
            return View();
        }

        // POST: Admin/UserAccounts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Username,PasswordEncrypted,UserRole")] UserAccount userAccount)
        {
            // kiểm tra trùng Username (nếu muốn)
            if (db.UserAccounts.Any(u => u.Username == userAccount.Username))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại.");
            }

            // kiểm tra role hợp lệ (nếu đang dùng RoleOptions)
            var validRoles = new[] { "Admin", "Customer" };
            if (!validRoles.Contains(userAccount.UserRole))
            {
                ModelState.AddModelError("UserRole", "Vai trò không hợp lệ.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.RoleList = new SelectList(validRoles, userAccount.UserRole);
                return View(userAccount);
            }

            // set ngày đăng ký tại đây
            userAccount.RegisteredAt = DateTime.Now;

            db.UserAccounts.Add(userAccount);
            db.SaveChanges();
            return RedirectToAction("Index");
        }


        // GET: Admin/UserAccounts/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var userAccount = db.UserAccounts.Find(id);
            if (userAccount == null)
                return HttpNotFound();

            ViewBag.RoleList = new SelectList(RoleOptions, userAccount.UserRole);
            return View(userAccount);
        }

        // POST: Admin/UserAccounts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Username,PasswordEncrypted,UserRole,RegisteredAt")] UserAccount userAccount)
        {
            // Không cho sửa Username trong form (đã dùng HiddenFor trong view)

            // 🔹 Kiểm tra UserRole hợp lệ
            if (!RoleOptions.Contains(userAccount.UserRole))
            {
                ModelState.AddModelError("UserRole", "Vai trò không hợp lệ.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.RoleList = new SelectList(RoleOptions, userAccount.UserRole);
                return View(userAccount);
            }

            db.Entry(userAccount).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }


        // GET: Admin/UserAccounts/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserAccount userAccount = db.UserAccounts.Find(id);
            if (userAccount == null)
            {
                return HttpNotFound();
            }
            return View(userAccount);
        }

        // POST: Admin/UserAccounts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            UserAccount userAccount = db.UserAccounts.Find(id);
            db.UserAccounts.Remove(userAccount);
            db.SaveChanges();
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
    }
}
