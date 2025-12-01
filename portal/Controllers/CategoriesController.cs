using portal.Models;
using portal.App_Start;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace portal.Controllers
{
    [AuthorizeUserAttribute]
    [RoleAuthorize(1, 2)] // Admin + Editor
    public class CategoriesController : Controller
    {
        private readonly PortalTinTucDBEntities1 db = new PortalTinTucDBEntities1();

        public ActionResult Index()
        {
            return View(db.Categories.OrderByDescending(c => c.created_at).ToList());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Category model)
        {
            if (ModelState.IsValid)
            {
                model.created_at = System.DateTime.Now;
                model.status = "ACTIVE";

                db.Categories.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var cat = db.Categories.Find(id);
            if (cat == null) return HttpNotFound();

            return View(cat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Category model)
        {
            if (ModelState.IsValid)
            {
                var cat = db.Categories.Find(model.category_id);
                cat.category_name = model.category_name;
                cat.description = model.description;
                cat.status = model.status;

                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Category category = db.Categories.Find(id);
            if (category == null) return HttpNotFound();

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Category category = db.Categories.Find(id);
            if (category == null) return HttpNotFound();

            db.Categories.Remove(category);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
