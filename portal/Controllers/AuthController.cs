using portal.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace portal.Controllers
{
    public class AuthController : Controller
    {
        private readonly PortalTinTucDBEntities1 db = new PortalTinTucDBEntities1();

        // GET: /Auth/Login
        public ActionResult Login()
        {
            if (Session["UserId"] != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password)
        {
            // username ở đây chính là giá trị từ input name="username"
            var user = db.Users.FirstOrDefault(u =>
                (u.email == username || u.username == username) &&
                u.password_hash == password
            );

            if (user == null)
            {
                ViewBag.Error = "Sai email / username hoặc mật khẩu!";
                return View();
            }

            Session["UserId"] = user.user_id;
            Session["FullName"] = user.full_name;
            Session["RoleId"] = user.role_id;

            return RedirectToAction("Index", "Home");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User model, string password)
        {
            if (string.IsNullOrWhiteSpace(model.username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(model.email) ||
                string.IsNullOrWhiteSpace(model.full_name))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin.";
                return View(model);
            }

            // Check username tồn tại
            var exist = db.Users.FirstOrDefault(u => u.username == model.username);
            if (exist != null)
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại!";
                return View(model);
            }

            // Check email tồn tại
            var mail = db.Users.FirstOrDefault(u => u.email == model.email);
            if (mail != null)
            {
                ViewBag.Error = "Email đã được sử dụng!";
                return View(model);
            }

            // Tạo user mới
            model.password_hash = password;   // nếu muốn mã hóa thì nói mình thêm sha256
            model.role_id = 4;                // 4 = Reader
            model.status = "ACTIVE";
            model.created_at = DateTime.Now;

            db.Users.Add(model);
            db.SaveChanges();

            TempData["Success"] = "Đăng ký thành công! Hãy đăng nhập.";
            return RedirectToAction("Login");
        }
    }
}
