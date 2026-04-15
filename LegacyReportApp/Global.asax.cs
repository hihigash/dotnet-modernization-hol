using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using LegacyReportApp.Helpers;
using log4net;

[assembly: log4net.Config.XmlConfigurator(Watch = true)]

namespace LegacyReportApp
{
    public class MvcApplication : HttpApplication
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(MvcApplication));

        protected void Application_Start()
        {
            Logger.Info("アプリケーションを起動しています...");

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Entity Framework Database Initializer
            System.Data.Entity.Database.SetInitializer(new DAL.DatabaseInitializer());

            // Service Locator の初期化
            BLL.ServiceLocator.Initialize();

            Logger.Info("アプリケーションの起動が完了しました。");
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var exception = Server.GetLastError();
            Logger.Error("未処理の例外が発生しました。", exception);

            Server.ClearError();

            var httpException = exception as HttpException;
            var statusCode = httpException?.GetHttpCode() ?? 500;

            var routeData = new RouteData();
            routeData.Values["controller"] = "Home";
            routeData.Values["action"] = "Error";

            HttpContext.Current.Session["LastError"] = AppHelper.GetStatusCodeErrorMessage(statusCode);
            HttpContext.Current.Session["ErrorStatusCode"] = statusCode;

            Response.StatusCode = statusCode;
            Response.TrySkipIisCustomErrors = true;

            IController controller = new Controllers.HomeController();
            var requestContext = new RequestContext(new HttpContextWrapper(Context), routeData);
            controller.Execute(requestContext);
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            HttpContext.Current.Items["RequestStartTime"] = DateTime.Now;
        }

        protected void Application_EndRequest(object sender, EventArgs e)
        {
            if (HttpContext.Current.Items["RequestStartTime"] is DateTime startTime)
            {
                var elapsed = DateTime.Now - startTime;
                if (elapsed.TotalMilliseconds > 1000)
                {
                    Logger.WarnFormat("リクエスト処理に時間がかかりました: {0} ({1:F0}ms)",
                        HttpContext.Current.Request.Url, elapsed.TotalMilliseconds);
                }
            }
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            Session["SessionStartTime"] = DateTime.Now;
            Logger.InfoFormat("新しいセッションが開始されました: {0}", Session.SessionID);
        }
    }
}
