using System;
using System.Web;
using log4net;

namespace LegacyReportApp.Modules
{
    /// <summary>
    /// カスタム HttpModule（レガシーパターン）
    /// Upgrade Agent が ASP.NET Core Middleware に変換する対象
    /// </summary>
    public class RequestLoggingModule : IHttpModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(RequestLoggingModule));

        public void Init(HttpApplication context)
        {
            context.BeginRequest += OnBeginRequest;
            context.EndRequest += OnEndRequest;
            context.Error += OnError;
        }

        private void OnBeginRequest(object sender, EventArgs e)
        {
            var app = (HttpApplication)sender;
            var request = app.Context.Request;

            app.Context.Items["ModuleRequestStart"] = DateTime.Now;

            Logger.DebugFormat("[{0}] {1} {2} from {3}",
                DateTime.Now.ToString("HH:mm:ss.fff"),
                request.HttpMethod,
                request.Url.PathAndQuery,
                request.UserHostAddress);
        }

        private void OnEndRequest(object sender, EventArgs e)
        {
            var app = (HttpApplication)sender;
            var response = app.Context.Response;

            if (app.Context.Items["ModuleRequestStart"] is DateTime startTime)
            {
                var elapsed = DateTime.Now - startTime;
                Logger.DebugFormat("[{0}] Response {1} in {2:F1}ms",
                    DateTime.Now.ToString("HH:mm:ss.fff"),
                    response.StatusCode,
                    elapsed.TotalMilliseconds);
            }
        }

        private void OnError(object sender, EventArgs e)
        {
            var app = (HttpApplication)sender;
            var error = app.Server.GetLastError();

            Logger.ErrorFormat("リクエスト処理中にエラーが発生しました: {0} {1} - {2}",
                app.Context.Request.HttpMethod,
                app.Context.Request.Url.PathAndQuery,
                error?.Message);
        }

        public void Dispose()
        {
            // Nothing to dispose
        }
    }
}
