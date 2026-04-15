using System.Web;
using System.Web.Mvc;

namespace LegacyReportApp.Helpers
{
    public class AdminAuthorizeAttribute : AuthorizeAttribute
    {
        public AdminAuthorizeAttribute()
        {
            Roles = RoleNames.Admin;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            var isAuthenticated =
                filterContext?.HttpContext?.User?.Identity != null &&
                filterContext.HttpContext.User.Identity.IsAuthenticated;

            if (isAuthenticated)
            {
                throw new HttpException(403, "Forbidden");
            }

            base.HandleUnauthorizedRequest(filterContext);
        }
    }
}
