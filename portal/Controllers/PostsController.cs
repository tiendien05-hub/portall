using portal.App_Start;
using portal.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace portal.Controllers
{
    [AuthorizeUser]
    public class PostsController : Controller
    {
        private readonly PortalTinTucDBEntities1 db = new PortalTinTucDBEntities1();

        // ================================ 
        // 1) QUẢN LÝ BÀI VIẾT 
        // ================================
        [RoleAuthorize(1, 2, 3)]
        public ActionResult Index()
        {
            var posts = db.Posts
                .Include(p => p.Category)
                .Include(p => p.User)
                .OrderByDescending(p => p.created_at)
                .ToList();

            return View(posts);
        }

        [RoleAuthorize(1, 2, 3)]
        public ActionResult Create()
        {
            LoadDropDowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RoleAuthorize(1, 2, 3)]
        public ActionResult Create(Post model)
        {
            if (ModelState.IsValid)
            {
                model.created_at = DateTime.Now;
                model.views = 0;

                if (string.IsNullOrEmpty(model.status))
                    model.status = "PUBLISHED";

                db.Posts.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            LoadDropDowns();
            return View(model);
        }

        [RoleAuthorize(1, 2, 3)]
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var post = db.Posts.Find(id);
            if (post == null) return HttpNotFound();

            LoadDropDowns();
            return View(post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RoleAuthorize(1, 2, 3)]
        public ActionResult Edit(Post model)
        {
            if (ModelState.IsValid)
            {
                var exist = db.Posts.Find(model.post_id);
                if (exist == null) return HttpNotFound();

                exist.title = model.title;
                exist.summary = model.summary;
                exist.content = model.content;
                exist.thumbnail = model.thumbnail;
                exist.category_id = model.category_id;
                exist.author_id = model.author_id;
                exist.status = model.status;
                exist.featured = model.featured;
                exist.updated_at = DateTime.Now;

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            LoadDropDowns();
            return View(model);
        }

        [RoleAuthorize(1, 2, 3)]
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var post = db.Posts
                .Include(p => p.Category)
                .Include(p => p.User)
                .FirstOrDefault(p => p.post_id == id);

            if (post == null) return HttpNotFound();

            return View(post);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [RoleAuthorize(1, 2, 3)]
        public ActionResult DeleteConfirmed(int id)
        {
            var post = db.Posts.Find(id);
            if (post != null)
            {
                db.Posts.Remove(post);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // ================================ 
        // 2) XEM CHI TIẾT BÀI VIẾT (PUBLIC) 
        // ================================
        [AllowAnonymous]
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var post = db.Posts
                .Include(p => p.Category)
                .Include(p => p.User)
                .FirstOrDefault(p => p.post_id == id);

            if (post == null) return HttpNotFound();

            // tăng lượt xem
            post.views++;
            db.SaveChanges();

            // LOAD COMMENT ĐÃ DUYỆT (PUBLISHED)
            var comments = db.Comments
                .Include(c => c.User)
                .Where(c => c.post_id == id && c.status == "PUBLISHED")
                .OrderByDescending(c => c.created_at)
                .ToList();

            var vm = new PostDetailViewModel
            {
                Post = post,
                Comments = comments
            };

            return View(vm);
        }

        // ================================ 
        // 3) THÊM BÌNH LUẬN (READER) 
        // ================================
        [AuthorizeUser]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddComment(int postId, string content)
        {
            if (Session["UserId"] == null)
            {
                TempData["CommentError"] = "Bạn phải đăng nhập để bình luận.";
                return RedirectToAction("Details", new { id = postId });
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["CommentError"] = "Nội dung bình luận không được để trống.";
                return RedirectToAction("Details", new { id = postId });
            }

            int userId = (int)Session["UserId"];

            // Nếu đã từng được duyệt thì auto duyệt
            bool hasApprovedBefore = db.Comments
                .Any(c => c.user_id == userId && c.status == "PUBLISHED");

            string newStatus = hasApprovedBefore ? "PUBLISHED" : "PENDING";

            var comment = new Comment
            {
                post_id = postId,
                user_id = userId,
                content = content,
                created_at = DateTime.Now,
                status = newStatus
            };

            db.Comments.Add(comment);
            db.SaveChanges();

            TempData["CommentSuccess"] =
                newStatus == "PUBLISHED"
                ? "Bình luận đã được đăng!"
                : "Bình luận của bạn đang chờ duyệt.";

            return RedirectToAction("Details", new { id = postId });
        }

        private void LoadDropDowns()
        {
            ViewBag.CategoryList = new SelectList(
                db.Categories.Where(c => c.status == "ACTIVE"),
                "category_id", "category_name"
            );

            ViewBag.AuthorList = new SelectList(
                db.Users.Where(u => u.role_id == 3),
                "user_id", "full_name"
            );
        }
    }
}
