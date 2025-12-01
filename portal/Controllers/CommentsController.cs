using System;
using System.Linq;
using System.Web.Mvc;
using portal.Models;

namespace portal.Controllers
{
    public class CommentsController : Controller
    {
        private PortalTinTucDBEntities1 db = new PortalTinTucDBEntities1();

        public ActionResult Index(string filter)
        {
            var comments = db.Comments
                .OrderByDescending(c => c.created_at)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter))
            {
                switch (filter.ToLower())
                {
                    case "pending":
                        comments = comments.Where(c => c.status == "PENDING");
                        break;

                    case "approved":
                        comments = comments.Where(c => c.status == "PUBLISHED");
                        break;

                    case "rejected":
                        comments = comments.Where(c => c.status == "REJECTED");
                        break;
                }
            }

            return View(comments.ToList());
        }

        public ActionResult Approve(int id)
        {
            var cmt = db.Comments.Find(id);
            if (cmt == null) return HttpNotFound();

            cmt.status = "PUBLISHED";
            cmt.updated_at = DateTime.Now;

            db.SaveChanges();
            TempData["msg"] = "Đã duyệt bình luận";

            return RedirectToAction("Index");
        }

        public ActionResult Reject(int id)
        {
            var cmt = db.Comments.Find(id);
            if (cmt == null) return HttpNotFound();

            cmt.status = "REJECTED";
            cmt.updated_at = DateTime.Now;

            db.SaveChanges();
            TempData["msg"] = "Đã từ chối bình luận";

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var cmt = db.Comments.Find(id);
            if (cmt == null) return HttpNotFound();

            db.Comments.Remove(cmt);
            db.SaveChanges();

            TempData["msg"] = "Đã xóa bình luận";
            return RedirectToAction("Index");
        }
    }
}
