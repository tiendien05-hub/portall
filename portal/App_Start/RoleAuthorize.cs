using System;
using System.Web;
using System.Web.Mvc;

namespace portal.App_Start
{
    // Dùng: [RoleAuthorize(1, 2)]  // ví dụ: chỉ Admin (1) + Editor (2)
    public class RoleAuthorize : AuthorizeAttribute
    {
        private readonly int[] allowedRoles;

        public RoleAuthorize(params int[] roles)
        {
            allowedRoles = roles;
        }

        // Kiểm tra quyền
        protected override bool AuthorizeCore(HttpContextBase context)
        {
            // Bỏ qua nếu chưa có session (đã xử lý ở OnAuthorization)
            var role = context.Session["RoleId"];
            if (role == null) return false;

            int r = Convert.ToInt32(role);
            return Array.Exists(allowedRoles, x => x == r);
        }

        // Xử lý redirect & bỏ qua trang Login / Logout
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var route = filterContext.RouteData;
            var controller = (string)route.Values["controller"];
            var action = (string)route.Values["action"];

            // 🔹 KHÔNG kiểm tra role với trang Login / Logout
            if (string.Equals(controller, "Auth", StringComparison.OrdinalIgnoreCase) &&
               (string.Equals(action, "Login", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(action, "Logout", StringComparison.OrdinalIgnoreCase)))
            {
                return; // cho đi thẳng
            }

            // Nếu chưa đăng nhập thì cho AuthorizeUser lo (nó sẽ redirect Login)
            if (filterContext.HttpContext.Session["UserId"] == null)
            {
                filterContext.Result = new RedirectResult("/Auth/Login");
                return;
            }

            // Gọi logic AuthorizeCore ở trên
            base.OnAuthorization(filterContext);

            // Nếu không đủ quyền -> chuyển về Login (hoặc trang 403 tuỳ Huy)
            if (filterContext.Result is HttpUnauthorizedResult)
            {
                filterContext.Result = new RedirectResult("/Auth/Login");
            }
        }
    }
}
