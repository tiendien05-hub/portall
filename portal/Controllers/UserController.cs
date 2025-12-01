using portal.App_Start;
using portal.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace portal.Controllers
{
    [AuthorizeUser]
    public class UserController : Controller
    {
        private readonly PortalTinTucDBEntities1 db = new PortalTinTucDBEntities1();

        // ================================
        // 1) TRANG HỒ SƠ
        // ================================
        public ActionResult Profile()
        {
            int userId = (int)Session["UserId"];
            var user = db.Users.Find(userId);

            if (user == null) return HttpNotFound();

            return View(user);
        }

        // ================================
        // 2) CẬP NHẬT THÔNG TIN
        // ================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateInfo(User model)
        {
            int userId = (int)Session["UserId"];
            var user = db.Users.Find(userId);

            if (user == null) return HttpNotFound();

            user.full_name = model.full_name;
            user.email = model.email;

            // ❌ KHÔNG update username vì form không gửi lên
            // user.username = model.username;

            db.SaveChanges();

            TempData["Success"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("Profile");
        }

        // ================================
        // 3) ĐỔI MẬT KHẨU
        // ================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(string oldPassword, string newPassword)
        {
            int userId = (int)Session["UserId"];
            var user = db.Users.Find(userId);

            if (user == null) return HttpNotFound();

            if (user.password_hash != oldPassword)
            {
                TempData["Error"] = "Mật khẩu cũ không đúng!";
                return RedirectToAction("Profile");
            }

            user.password_hash = newPassword;
            db.SaveChanges();

            TempData["Success"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Profile");
        }

        // ================================
        // 4) LỊCH SỬ BÌNH LUẬN
        // ================================
        public ActionResult MyComments()
        {
            int userId = (int)Session["UserId"];

            var comments = db.Comments
                .Where(c => c.user_id == userId)
                .OrderByDescending(c => c.created_at)
                .ToList();

            return View(comments);
        }
    }
}
