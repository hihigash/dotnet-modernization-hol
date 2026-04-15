using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using LegacyReportApp.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LegacyReportApp.Tests.Helpers
{
    [TestClass]
    public class AdminAuthorizeAttributeTest
    {
        [TestMethod]
        public void HandleUnauthorizedRequest_Throws403ForAuthenticatedNonAdmin()
        {
            var attribute = new TestableAdminAuthorizeAttribute();
            var context = CreateAuthorizationContext(
                new GenericPrincipal(new TestIdentity("user@example.com", true), new string[0]));

            try
            {
                attribute.InvokeHandleUnauthorizedRequest(context);
                Assert.Fail("403 エラーが送出されることを期待していました。");
            }
            catch (HttpException ex)
            {
                Assert.AreEqual(403, ex.GetHttpCode());
            }
        }

        [TestMethod]
        public void HandleUnauthorizedRequest_ReturnsHttpUnauthorizedForUnauthenticatedUser()
        {
            var attribute = new TestableAdminAuthorizeAttribute();
            var context = CreateAuthorizationContext(
                new GenericPrincipal(new TestIdentity(string.Empty, false), new string[0]));

            attribute.InvokeHandleUnauthorizedRequest(context);

            Assert.IsInstanceOfType(context.Result, typeof(HttpUnauthorizedResult));
        }

        private static AuthorizationContext CreateAuthorizationContext(IPrincipal user)
        {
            var controller = new TestController();
            var controllerContext = new ControllerContext(new StubHttpContext(user), new RouteData(), controller);
            var actionDescriptor = new ReflectedActionDescriptor(
                typeof(TestController).GetMethod("Index"),
                "Index",
                new ReflectedControllerDescriptor(typeof(TestController)));

            return new AuthorizationContext(controllerContext, actionDescriptor);
        }

        private sealed class TestableAdminAuthorizeAttribute : AdminAuthorizeAttribute
        {
            public void InvokeHandleUnauthorizedRequest(AuthorizationContext filterContext)
            {
                base.HandleUnauthorizedRequest(filterContext);
            }
        }

        private sealed class TestController : Controller
        {
            public ActionResult Index()
            {
                return new EmptyResult();
            }
        }

        private sealed class StubHttpContext : HttpContextBase
        {
            private readonly IPrincipal _user;

            public StubHttpContext(IPrincipal user)
            {
                _user = user;
            }

            public override IPrincipal User
            {
                get { return _user; }
                set { }
            }
        }

        private sealed class TestIdentity : IIdentity
        {
            public TestIdentity(string name, bool isAuthenticated)
            {
                Name = name;
                IsAuthenticated = isAuthenticated;
            }

            public string AuthenticationType
            {
                get { return "Test"; }
            }

            public bool IsAuthenticated { get; private set; }

            public string Name { get; private set; }
        }
    }
}
