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
    [AdminAuthorize]
    public class ProductController : Controller
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ProductController));

        private IProductService GetService()
        {
            return ServiceLocator.Resolve<IProductService>();
        }

        // GET: Product
        public ActionResult Index(string keyword, string category, int? page)
        {
            var service = GetService();
            var products = service.Search(keyword, category);
            var pageSize = ConfigHelper.GetPageSize();
            var pageNumber = page ?? 1;

            ViewBag.Keyword = keyword;
            ViewBag.Category = category;
            ViewBag.Categories = new SelectList(service.GetCategories());
            ViewBag.SuccessMessage = AppHelper.ConsumeMessage("SuccessMessage");

            return View(products.ToPagedList(pageNumber, pageSize));
        }

        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            var service = GetService();
            var product = service.GetById(id);
            if (product == null)
            {
                return HttpNotFound("指定された商品が見つかりません。");
            }
            return View(product);
        }

        // GET: Product/Create
        public ActionResult Create()
        {
            var service = GetService();
            ViewBag.Categories = new SelectList(service.GetCategories());
            ViewBag.DefaultTaxRate = ConfigHelper.GetDefaultTaxRate();

            return View(new ProductViewModel
            {
                IsActive = true,
                TaxRate = ConfigHelper.GetDefaultTaxRate()
            });
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductViewModel model)
        {
            var service = GetService();

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(service.GetCategories());
                return View(model);
            }

            try
            {
                if (!service.IsCodeUnique(model.ProductCode))
                {
                    ModelState.AddModelError("ProductCode", "この商品コードは既に使用されています。");
                    ViewBag.Categories = new SelectList(service.GetCategories());
                    return View(model);
                }

                var product = new Product
                {
                    ProductCode = model.ProductCode,
                    ProductName = model.ProductName,
                    Description = model.Description,
                    UnitPrice = model.UnitPrice,
                    TaxRate = model.TaxRate,
                    Category = model.Category,
                    IsActive = model.IsActive
                };

                service.Create(product);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Logger.Error("商品の作成でエラーが発生しました。", ex);
                ModelState.AddModelError("", AppHelper.GetUserFriendlyErrorMessage(ex, "商品の登録に失敗しました。しばらくしてから再試行してください。"));
                ViewBag.Categories = new SelectList(service.GetCategories());
                return View(model);
            }
        }

        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            var service = GetService();
            var product = service.GetById(id);
            if (product == null)
            {
                return HttpNotFound("指定された商品が見つかりません。");
            }

            ViewBag.Categories = new SelectList(service.GetCategories());

            var model = new ProductViewModel
            {
                Id = product.Id,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                Description = product.Description,
                UnitPrice = product.UnitPrice,
                TaxRate = product.TaxRate,
                Category = product.Category,
                IsActive = product.IsActive
            };

            return View(model);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductViewModel model)
        {
            var service = GetService();

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(service.GetCategories());
                return View(model);
            }

            try
            {
                if (!service.IsCodeUnique(model.ProductCode, model.Id))
                {
                    ModelState.AddModelError("ProductCode", "この商品コードは既に使用されています。");
                    ViewBag.Categories = new SelectList(service.GetCategories());
                    return View(model);
                }

                var product = new Product
                {
                    Id = model.Id,
                    ProductCode = model.ProductCode,
                    ProductName = model.ProductName,
                    Description = model.Description,
                    UnitPrice = model.UnitPrice,
                    TaxRate = model.TaxRate,
                    Category = model.Category,
                    IsActive = model.IsActive
                };

                service.Update(product);
                AppHelper.SetSuccessMessage($"商品「{product.ProductName}」を更新しました。");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Logger.Error("商品の更新でエラーが発生しました。", ex);
                ModelState.AddModelError("", AppHelper.GetUserFriendlyErrorMessage(ex, "商品の更新に失敗しました。しばらくしてから再試行してください。"));
                ViewBag.Categories = new SelectList(service.GetCategories());
                return View(model);
            }
        }

        // POST: Product/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var service = GetService();
                service.Delete(id);
                AppHelper.SetSuccessMessage("商品を無効化しました。");
            }
            catch (Exception ex)
            {
                Logger.Error("商品の削除でエラーが発生しました。", ex);
                AppHelper.SetErrorMessage("商品の無効化に失敗しました。");
            }

            return RedirectToAction("Index");
        }

        // JSON API: 商品情報を取得（見積書・請求書作成画面で使用）
        [OverrideAuthorization]
        [Authorize]
        public JsonResult GetProductInfo(int id)
        {
            var service = GetService();
            var product = service.GetById(id);
            if (product == null)
            {
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                success = true,
                productName = product.ProductName,
                unitPrice = product.UnitPrice,
                taxRate = product.TaxRate
            }, JsonRequestBehavior.AllowGet);
        }
    }
}
