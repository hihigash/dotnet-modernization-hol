using System;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Text;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using log4net;
using LegacyReportApp.Models;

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

        public static bool IsCurrentUserInRole(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
            {
                return false;
            }

            var httpContext = HttpContext.Current;
            if (httpContext?.User?.Identity == null || !httpContext.User.Identity.IsAuthenticated)
            {
                return false;
            }

            return httpContext.User.IsInRole(role);
        }

        public static bool IsCurrentUserAdmin()
        {
            return IsCurrentUserInRole(RoleNames.Admin);
        }

        public static IHtmlString RenderEstimateAdminActions(Estimate estimate, UrlHelper urlHelper)
        {
            if (estimate == null || urlHelper == null || !IsCurrentUserAdmin())
            {
                return MvcHtmlString.Empty;
            }

            var html = new StringBuilder();

            if (estimate.Status == EstimateStatus.Draft)
            {
                AppendPostActionButton(
                    html,
                    urlHelper.Action("UpdateStatus", "Estimate", new { id = estimate.Id, status = EstimateStatus.Issued }),
                    "btn btn-info",
                    "発行する");
            }

            if (estimate.Status == EstimateStatus.Issued)
            {
                AppendPostActionButton(
                    html,
                    urlHelper.Action("UpdateStatus", "Estimate", new { id = estimate.Id, status = EstimateStatus.Accepted }),
                    "btn btn-success",
                    "承認する");
            }

            if (estimate.Status == EstimateStatus.Accepted)
            {
                AppendPostActionButton(
                    html,
                    urlHelper.Action("CreateFromEstimate", "Invoice", new { estimateId = estimate.Id }),
                    "btn btn-warning",
                    "請求書を作成",
                    "この見積書から請求書を作成しますか？");
            }

            return MvcHtmlString.Create(html.ToString());
        }

        public static IHtmlString RenderInvoiceAdminActions(Invoice invoice, UrlHelper urlHelper)
        {
            if (invoice == null || urlHelper == null || !IsCurrentUserAdmin())
            {
                return MvcHtmlString.Empty;
            }

            var html = new StringBuilder();

            if (invoice.Status == InvoiceStatus.Draft)
            {
                AppendPostActionButton(
                    html,
                    urlHelper.Action("UpdateStatus", "Invoice", new { id = invoice.Id, status = InvoiceStatus.Issued }),
                    "btn btn-info",
                    "発行する");
            }

            if (invoice.Status == InvoiceStatus.Issued)
            {
                AppendPostActionButton(
                    html,
                    urlHelper.Action("UpdateStatus", "Invoice", new { id = invoice.Id, status = InvoiceStatus.Paid }),
                    "btn btn-success",
                    "入金済にする");
            }

            return MvcHtmlString.Create(html.ToString());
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

        public static string GetUserFriendlyErrorMessage(Exception ex, string fallbackMessage)
        {
            if (ex == null)
            {
                return fallbackMessage;
            }

            if (ex is UserVisibleException || ex is ValidationException)
            {
                return ex.Message;
            }

            return fallbackMessage;
        }

        public static string GetStatusCodeErrorMessage(int statusCode)
        {
            switch (statusCode)
            {
                case 401:
                case 403:
                    return "この操作を実行する権限がありません。";
                case 404:
                    return "指定されたページが見つかりません。";
                default:
                    return "システムエラーが発生しました。しばらくしてから再試行してください。";
            }
        }

        private static void AppendPostActionButton(
            StringBuilder html,
            string actionUrl,
            string buttonCssClass,
            string buttonText,
            string confirmMessage = null)
        {
            if (html == null || string.IsNullOrWhiteSpace(actionUrl))
            {
                return;
            }

            html.Append("<form action=\"");
            html.Append(HttpUtility.HtmlAttributeEncode(actionUrl));
            html.Append("\" method=\"post\" style=\"display:inline\">");
            html.Append(AntiForgery.GetHtml().ToHtmlString());
            html.Append("<button type=\"submit\" class=\"");
            html.Append(HttpUtility.HtmlAttributeEncode(buttonCssClass));
            html.Append("\"");

            if (!string.IsNullOrWhiteSpace(confirmMessage))
            {
                var onclick = "return confirm('" + HttpUtility.JavaScriptStringEncode(confirmMessage) + "')";
                html.Append(" onclick=\"");
                html.Append(HttpUtility.HtmlAttributeEncode(onclick));
                html.Append("\"");
            }

            html.Append(">");
            html.Append(HttpUtility.HtmlEncode(buttonText));
            html.Append("</button></form>");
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
