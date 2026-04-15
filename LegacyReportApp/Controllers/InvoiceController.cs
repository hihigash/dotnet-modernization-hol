using System;
using System.Linq;
using System.Web.Mvc;
using LegacyReportApp.BLL;
using LegacyReportApp.Helpers;
using LegacyReportApp.Models;
using LegacyReportApp.ViewModels;
using log4net;
using PagedList;

namespace LegacyReportApp.Controllers
{
    public class InvoiceController : Controller
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(InvoiceController));

        private IInvoiceService GetService() => ServiceLocator.Resolve<IInvoiceService>();
        private ICustomerService GetCustomerService() => ServiceLocator.Resolve<ICustomerService>();
        private IProductService GetProductService() => ServiceLocator.Resolve<IProductService>();

        // GET: Invoice
        public ActionResult Index(SearchViewModel search)
        {
            var service = GetService();
            var invoices = service.Search(search.Keyword, search.Status, search.DateFrom, search.DateTo, search.CustomerId);
            var pageSize = ConfigHelper.GetPageSize();

            ViewBag.Search = search;
            ViewBag.Statuses = new SelectList(InvoiceStatus.All.Select(s => new { Value = s, Text = InvoiceStatus.ToJapanese(s) }), "Value", "Text", search.Status);
            ViewBag.Customers = new SelectList(GetCustomerService().GetActiveCustomers(), "Id", "CompanyName", search.CustomerId);
            ViewBag.SuccessMessage = AppHelper.ConsumeMessage("SuccessMessage");

            return View(invoices.ToPagedList(search.Page, pageSize));
        }

        // GET: Invoice/Details/5
        public ActionResult Details(int id)
        {
            var service = GetService();
            var invoice = service.GetWithDetails(id);
            if (invoice == null)
            {
                return HttpNotFound("指定された請求書が見つかりません。");
            }

            ViewBag.CompanyName = ConfigHelper.GetCompanyName();
            ViewBag.AdminActionsHtml = AppHelper.RenderInvoiceAdminActions(invoice, Url).ToHtmlString();
            return View(invoice);
        }

        // GET: Invoice/Create
        public ActionResult Create()
        {
            var model = new InvoiceViewModel();

            ViewBag.Customers = new SelectList(GetCustomerService().GetActiveCustomers(), "Id", "CompanyName");
            ViewBag.Products = new SelectList(GetProductService().GetActiveProducts(), "Id", "ProductName");
            ViewBag.DefaultTaxRate = ConfigHelper.GetDefaultTaxRate();

            return View(model);
        }

        // POST: Invoice/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(InvoiceViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Customers = new SelectList(GetCustomerService().GetActiveCustomers(), "Id", "CompanyName", model.CustomerId);
                ViewBag.Products = new SelectList(GetProductService().GetActiveProducts(), "Id", "ProductName");
                ViewBag.DefaultTaxRate = ConfigHelper.GetDefaultTaxRate();
                return View(model);
            }

            try
            {
                var service = GetService();
                service.Create(model);
                AppHelper.SetSuccessMessage("請求書を作成しました。");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Logger.Error("請求書の作成でエラーが発生しました。", ex);
                ModelState.AddModelError("", AppHelper.GetUserFriendlyErrorMessage(ex, "請求書の作成に失敗しました。しばらくしてから再試行してください。"));
                ViewBag.Customers = new SelectList(GetCustomerService().GetActiveCustomers(), "Id", "CompanyName", model.CustomerId);
                ViewBag.Products = new SelectList(GetProductService().GetActiveProducts(), "Id", "ProductName");
                ViewBag.DefaultTaxRate = ConfigHelper.GetDefaultTaxRate();
                return View(model);
            }
        }

        // POST: Invoice/CreateFromEstimate/5
        [AdminAuthorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateFromEstimate(int estimateId)
        {
            try
            {
                var service = GetService();
                service.CreateFromEstimate(estimateId);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Logger.Error("見積書からの請求書作成でエラーが発生しました。", ex);
                AppHelper.SetErrorMessage(AppHelper.GetUserFriendlyErrorMessage(ex, "請求書の作成に失敗しました。しばらくしてから再試行してください。"));
                return RedirectToAction("Details", "Estimate", new { id = estimateId });
            }
        }

        // GET: Invoice/Print/5
        public ActionResult Print(int id)
        {
            var service = GetService();
            var invoice = service.GetWithDetails(id);
            if (invoice == null)
            {
                return HttpNotFound("指定された請求書が見つかりません。");
            }

            ViewBag.CompanyName = ConfigHelper.GetCompanyName();
            ViewBag.PrintDate = DateTime.Now;

            return View(invoice);
        }

        // POST: Invoice/UpdateStatus
        [AdminAuthorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int id, string status)
        {
            try
            {
                var service = GetService();
                service.UpdateStatus(id, status);
                AppHelper.SetSuccessMessage($"請求書のステータスを「{InvoiceStatus.ToJapanese(status)}」に更新しました。");
            }
            catch (Exception ex)
            {
                Logger.Error("請求書のステータス更新でエラーが発生しました。", ex);
                AppHelper.SetErrorMessage("ステータスの更新に失敗しました。");
            }

            return RedirectToAction("Details", new { id });
        }
    }
}
