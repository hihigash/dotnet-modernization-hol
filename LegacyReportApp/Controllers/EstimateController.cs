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
    public class EstimateController : Controller
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(EstimateController));

        private IEstimateService GetService() => ServiceLocator.Resolve<IEstimateService>();
        private ICustomerService GetCustomerService() => ServiceLocator.Resolve<ICustomerService>();
        private IProductService GetProductService() => ServiceLocator.Resolve<IProductService>();

        // GET: Estimate
        public ActionResult Index(SearchViewModel search)
        {
            var service = GetService();
            var estimates = service.Search(search.Keyword, search.Status, search.DateFrom, search.DateTo, search.CustomerId);
            var pageSize = ConfigHelper.GetPageSize();

            ViewBag.Search = search;
            ViewBag.Statuses = new SelectList(EstimateStatus.All.Select(s => new { Value = s, Text = EstimateStatus.ToJapanese(s) }), "Value", "Text", search.Status);
            ViewBag.Customers = new SelectList(GetCustomerService().GetActiveCustomers(), "Id", "CompanyName", search.CustomerId);
            ViewBag.SuccessMessage = AppHelper.ConsumeMessage("SuccessMessage");

            return View(estimates.ToPagedList(search.Page, pageSize));
        }

        // GET: Estimate/Details/5
        public ActionResult Details(int id)
        {
            var service = GetService();
            var estimate = service.GetWithDetails(id);
            if (estimate == null)
            {
                return HttpNotFound("指定された見積書が見つかりません。");
            }

            ViewBag.CompanyName = ConfigHelper.GetCompanyName();
            ViewBag.AdminActionsHtml = AppHelper.RenderEstimateAdminActions(estimate, Url).ToHtmlString();
            return View(estimate);
        }

        // GET: Estimate/Create
        public ActionResult Create()
        {
            var model = new EstimateViewModel();

            ViewBag.Customers = new SelectList(GetCustomerService().GetActiveCustomers(), "Id", "CompanyName");
            ViewBag.Products = new SelectList(GetProductService().GetActiveProducts(), "Id", "ProductName");
            ViewBag.DefaultTaxRate = ConfigHelper.GetDefaultTaxRate();

            return View(model);
        }

        // POST: Estimate/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(EstimateViewModel model)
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
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Logger.Error("見積書の作成でエラーが発生しました。", ex);
                ModelState.AddModelError("", AppHelper.GetUserFriendlyErrorMessage(ex, "見積書の作成に失敗しました。しばらくしてから再試行してください。"));
                ViewBag.Customers = new SelectList(GetCustomerService().GetActiveCustomers(), "Id", "CompanyName", model.CustomerId);
                ViewBag.Products = new SelectList(GetProductService().GetActiveProducts(), "Id", "ProductName");
                ViewBag.DefaultTaxRate = ConfigHelper.GetDefaultTaxRate();
                return View(model);
            }
        }

        // GET: Estimate/Print/5
        public ActionResult Print(int id)
        {
            var service = GetService();
            var estimate = service.GetWithDetails(id);
            if (estimate == null)
            {
                return HttpNotFound("指定された見積書が見つかりません。");
            }

            ViewBag.CompanyName = ConfigHelper.GetCompanyName();
            ViewBag.PrintDate = DateTime.Now;

            return View(estimate);
        }

        // POST: Estimate/UpdateStatus
        [AdminAuthorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int id, string status)
        {
            try
            {
                var service = GetService();
                service.UpdateStatus(id, status);
                AppHelper.SetSuccessMessage($"見積書のステータスを「{EstimateStatus.ToJapanese(status)}」に更新しました。");
            }
            catch (Exception ex)
            {
                Logger.Error("見積書のステータス更新でエラーが発生しました。", ex);
                AppHelper.SetErrorMessage("ステータスの更新に失敗しました。");
            }

            return RedirectToAction("Details", new { id });
        }
    }
}
