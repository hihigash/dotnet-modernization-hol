using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LegacyReportApp.BLL;
using LegacyReportApp.DAL;
using LegacyReportApp.Helpers;
using LegacyReportApp.Models;
using LegacyReportApp.ViewModels;
using log4net;

namespace LegacyReportApp.Controllers
{
    public class HomeController : Controller
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(HomeController));

        public ActionResult Index()
        {
            Logger.Info("ダッシュボードを表示します。");

            try
            {
                var customerService = ServiceLocator.Resolve<ICustomerService>();
                var productService = ServiceLocator.Resolve<IProductService>();
                var estimateService = ServiceLocator.Resolve<IEstimateService>();
                var invoiceService = ServiceLocator.Resolve<IInvoiceService>();

                var model = new DashboardViewModel
                {
                    TotalCustomers = customerService.GetActiveCustomers().Count(),
                    TotalProducts = productService.GetActiveProducts().Count(),

                    EstimateDraftCount = estimateService.CountByStatus(EstimateStatus.Draft),
                    EstimateIssuedCount = estimateService.CountByStatus(EstimateStatus.Issued),
                    EstimateAcceptedCount = estimateService.CountByStatus(EstimateStatus.Accepted),
                    EstimateTotalCount = estimateService.CountByStatus(EstimateStatus.Draft) +
                                        estimateService.CountByStatus(EstimateStatus.Issued) +
                                        estimateService.CountByStatus(EstimateStatus.Accepted) +
                                        estimateService.CountByStatus(EstimateStatus.Rejected) +
                                        estimateService.CountByStatus(EstimateStatus.Invoiced),

                    InvoiceDraftCount = invoiceService.CountByStatus(InvoiceStatus.Draft),
                    InvoiceIssuedCount = invoiceService.CountByStatus(InvoiceStatus.Issued),
                    InvoicePaidCount = invoiceService.CountByStatus(InvoiceStatus.Paid),
                    InvoiceOverdueCount = invoiceService.CountByStatus(InvoiceStatus.Overdue),
                    InvoiceTotalCount = invoiceService.CountByStatus(InvoiceStatus.Draft) +
                                       invoiceService.CountByStatus(InvoiceStatus.Issued) +
                                       invoiceService.CountByStatus(InvoiceStatus.Paid) +
                                       invoiceService.CountByStatus(InvoiceStatus.Overdue) +
                                       invoiceService.CountByStatus(InvoiceStatus.Cancelled),
                    InvoiceIssuedAmount = invoiceService.GetTotalAmountByStatus(InvoiceStatus.Issued),
                    InvoicePaidAmount = invoiceService.GetTotalAmountByStatus(InvoiceStatus.Paid),

                    RecentEstimates = estimateService.GetRecentEstimates(5),
                    RecentInvoices = invoiceService.GetRecentInvoices(5)
                };

                // Session からメッセージを取得
                ViewBag.SuccessMessage = AppHelper.ConsumeMessage("SuccessMessage");
                ViewBag.ErrorMessage = AppHelper.ConsumeMessage("ErrorMessage");
                ViewBag.AppName = ConfigHelper.GetAppName();
                ViewBag.CompanyName = ConfigHelper.GetCompanyName();

                return View(model);
            }
            catch (Exception ex)
            {
                Logger.Error("ダッシュボードの表示でエラーが発生しました。", ex);
                return View(new DashboardViewModel());
            }
        }

        public ActionResult Error()
        {
            var statusCode = Session["ErrorStatusCode"] as int? ?? 500;
            var errorMessage = Session["LastError"] as string ?? AppHelper.GetStatusCodeErrorMessage(statusCode);
            ViewBag.ErrorMessage = errorMessage;
            ViewBag.StatusCode = statusCode;
            return View();
        }

        [AllowAnonymous]
        public ActionResult About()
        {
            ViewBag.Message = "帳票管理システム - .NET Migration デモ用アプリケーション";
            ViewBag.Version = typeof(MvcApplication).Assembly.GetName().Version.ToString();
            return View();
        }
    }
}
