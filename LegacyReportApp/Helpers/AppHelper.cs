using System;
using System.Configuration;
using System.Web;
using log4net;

namespace LegacyReportApp.Helpers
{
    /// <summary>
    /// 静的ヘルパークラス（レガシーパターン）
    /// HttpContext.Current を直接使用 → Upgrade Agent が IHttpContextAccessor に変換する対象
    /// </summary>
    public static class AppHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(AppHelper));

        /// <summary>
        /// 現在のログインユーザー名を取得
        /// HttpContext.Current を直接参照するレガシーパターン
        /// </summary>
        public static string GetCurrentUserName()
        {
            var httpContext = HttpContext.Current;
            if (httpContext == null || httpContext.User == null || !httpContext.User.Identity.IsAuthenticated)
            {
                return "anonymous";
            }
            return httpContext.User.Identity.Name;
        }

        /// <summary>
        /// 現在のユーザーの表示名を取得
        /// </summary>
        public static string GetCurrentUserDisplayName()
        {
            var httpContext = HttpContext.Current;
            if (httpContext?.User?.Identity == null || !httpContext.User.Identity.IsAuthenticated)
            {
                return "ゲスト";
            }

            // Session から表示名を取得するレガシーパターン
            var displayName = httpContext.Session?["UserDisplayName"] as string;
            return displayName ?? httpContext.User.Identity.Name;
        }

        /// <summary>
        /// アプリケーションの物理パスを取得
        /// HttpServerUtility を使用するレガシーパターン
        /// </summary>
        public static string GetAppPhysicalPath()
        {
            return HttpContext.Current.Server.MapPath("~/");
        }

        /// <summary>
        /// セッションに成功メッセージを設定
        /// </summary>
        public static void SetSuccessMessage(string message)
        {
            if (HttpContext.Current?.Session != null)
            {
                HttpContext.Current.Session["SuccessMessage"] = message;
            }
        }

        /// <summary>
        /// セッションにエラーメッセージを設定
        /// </summary>
        public static void SetErrorMessage(string message)
        {
            if (HttpContext.Current?.Session != null)
            {
                HttpContext.Current.Session["ErrorMessage"] = message;
            }
        }

        /// <summary>
        /// セッションからメッセージを取得して削除
        /// </summary>
        public static string ConsumeMessage(string key)
        {
            var httpContext = HttpContext.Current;
            if (httpContext?.Session == null) return null;

            var message = httpContext.Session[key] as string;
            if (message != null)
            {
                httpContext.Session.Remove(key);
            }
            return message;
        }

        /// <summary>
        /// 金額をフォーマットする
        /// </summary>
        public static string FormatCurrency(decimal amount)
        {
            var format = ConfigurationManager.AppSettings["CurrencyFormat"] ?? "¥{0:#,##0}";
            return string.Format(format, amount);
        }

        /// <summary>
        /// 日付をフォーマットする
        /// </summary>
        public static string FormatDate(DateTime? date)
        {
            if (!date.HasValue) return string.Empty;
            var format = ConfigurationManager.AppSettings["DateFormat"] ?? "yyyy/MM/dd";
            return date.Value.ToString(format);
        }

        /// <summary>
        /// クライアントのIPアドレスを取得
        /// </summary>
        public static string GetClientIpAddress()
        {
            var httpContext = HttpContext.Current;
            if (httpContext == null) return "unknown";

            var ip = httpContext.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ip))
            {
                ip = httpContext.Request.ServerVariables["REMOTE_ADDR"];
            }
            return ip ?? "unknown";
        }
    }
}
