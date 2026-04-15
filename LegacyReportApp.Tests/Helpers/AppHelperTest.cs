using System;
using System.IO;
using System.Security.Principal;
using System.Web;
using LegacyReportApp.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LegacyReportApp.Tests.Helpers
{
    [TestClass]
    public class AppHelperTest
    {
        private HttpContext _originalHttpContext;

        [TestInitialize]
        public void SetUp()
        {
            _originalHttpContext = HttpContext.Current;
        }

        [TestCleanup]
        public void TearDown()
        {
            HttpContext.Current = _originalHttpContext;
        }

        [TestMethod]
        public void GetUserFriendlyErrorMessage_ReturnsUserVisibleExceptionMessage()
        {
            var result = AppHelper.GetUserFriendlyErrorMessage(
                new UserVisibleException("この見積書は既に請求済みです。"),
                "請求書の作成に失敗しました。しばらくしてから再試行してください。");

            Assert.AreEqual("この見積書は既に請求済みです。", result);
        }

        [TestMethod]
        public void GetUserFriendlyErrorMessage_HidesUnexpectedExceptionMessage()
        {
            var result = AppHelper.GetUserFriendlyErrorMessage(
                new InvalidOperationException("System.Data.Entity.DynamicProxies.Customer_xxx?.CompanyName"),
                "請求書の作成に失敗しました。しばらくしてから再試行してください。");

            Assert.AreEqual("請求書の作成に失敗しました。しばらくしてから再試行してください。", result);
        }

        [TestMethod]
        public void GetStatusCodeErrorMessage_ReturnsNotFoundMessageFor404()
        {
            var result = AppHelper.GetStatusCodeErrorMessage(404);

            Assert.AreEqual("指定されたページが見つかりません。", result);
        }

        [TestMethod]
        public void IsCurrentUserAdmin_ReturnsTrueForAdminRole()
        {
            SetCurrentUser("admin@example.com", RoleNames.Admin);

            Assert.IsTrue(AppHelper.IsCurrentUserAdmin());
        }

        [TestMethod]
        public void IsCurrentUserAdmin_ReturnsFalseForNonAdminRole()
        {
            SetCurrentUser("user@example.com", RoleNames.User);

            Assert.IsFalse(AppHelper.IsCurrentUserAdmin());
        }

        private static void SetCurrentUser(string userName, params string[] roles)
        {
            var httpContext = new HttpContext(
                new HttpRequest("", "http://localhost/", ""),
                new HttpResponse(new StringWriter()));

            httpContext.User = new GenericPrincipal(new GenericIdentity(userName), roles);
            HttpContext.Current = httpContext;
        }
    }
}
