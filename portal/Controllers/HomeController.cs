using portal.Models;
using System.Linq;
using System.Web.Mvc;

namespace portal.Controllers
{
    public class HomeController : Controller
    {
        private readonly PortalTinTucDBEntities1 db = new PortalTinTucDBEntities1();

        public ActionResult Index()
        {
            var vm = new HomePageViewModel
            {
                FeaturedPosts = db.Posts
                    .OrderByDescending(x => x.views)
                    .Take(10) // muốn hiển thị nhiều tin nổi bật hơn thì chỉnh số này
                    .ToList(),

                LatestPosts = db.Posts
                    .OrderByDescending(x => x.created_at)
                    .Take(10)
                    .ToList(),

                PopularCategories = db.Categories
                    .OrderByDescending(c => c.Posts.Count)
                    .Take(6)
                    .ToList(),

                TotalPosts = db.Posts.Count(),
                TotalCategories = db.Categories.Count()
            };

            return View(vm);
        }



        public ActionResult About()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }
    }
}
