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
    public class CustomerController : Controller
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(CustomerController));

        private ICustomerService GetService()
        {
            return ServiceLocator.Resolve<ICustomerService>();
        }

        // GET: Customer
        public ActionResult Index(string keyword, int? page)
        {
            var service = GetService();
            var customers = service.Search(keyword);
            var pageSize = ConfigHelper.GetPageSize();
            var pageNumber = page ?? 1;

            ViewBag.Keyword = keyword;
            ViewBag.SuccessMessage = AppHelper.ConsumeMessage("SuccessMessage");

            return View(customers.ToPagedList(pageNumber, pageSize));
        }

        // GET: Customer/Details/5
        public ActionResult Details(int id)
        {
            var service = GetService();
            var customer = service.GetById(id);
            if (customer == null)
            {
                return HttpNotFound("指定された顧客が見つかりません。");
            }
            return View(customer);
        }

        // GET: Customer/Create
        public ActionResult Create()
        {
            return View(new CustomerViewModel { IsActive = true });
        }

        // POST: Customer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CustomerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var service = GetService();

                if (!service.IsCodeUnique(model.CustomerCode))
                {
                    ModelState.AddModelError("CustomerCode", "この顧客コードは既に使用されています。");
                    return View(model);
                }

                var customer = new Customer
                {
                    CustomerCode = model.CustomerCode,
                    CompanyName = model.CompanyName,
                    Department = model.Department,
                    ContactName = model.ContactName,
                    Email = model.Email,
                    Phone = model.Phone,
                    PostalCode = model.PostalCode,
                    Address = model.Address,
                    IsActive = model.IsActive
                };

                service.Create(customer);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Logger.Error("顧客の作成でエラーが発生しました。", ex);
                ModelState.AddModelError("", AppHelper.GetUserFriendlyErrorMessage(ex, "顧客の登録に失敗しました。しばらくしてから再試行してください。"));
                return View(model);
            }
        }

        // GET: Customer/Edit/5
        public ActionResult Edit(int id)
        {
            var service = GetService();
            var customer = service.GetById(id);
            if (customer == null)
            {
                return HttpNotFound("指定された顧客が見つかりません。");
            }

            var model = new CustomerViewModel
            {
                Id = customer.Id,
                CustomerCode = customer.CustomerCode,
                CompanyName = customer.CompanyName,
                Department = customer.Department,
                ContactName = customer.ContactName,
                Email = customer.Email,
                Phone = customer.Phone,
                PostalCode = customer.PostalCode,
                Address = customer.Address,
                IsActive = customer.IsActive
            };

            return View(model);
        }

        // POST: Customer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CustomerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var service = GetService();

                if (!service.IsCodeUnique(model.CustomerCode, model.Id))
                {
                    ModelState.AddModelError("CustomerCode", "この顧客コードは既に使用されています。");
                    return View(model);
                }

                var customer = new Customer
                {
                    Id = model.Id,
                    CustomerCode = model.CustomerCode,
                    CompanyName = model.CompanyName,
                    Department = model.Department,
                    ContactName = model.ContactName,
                    Email = model.Email,
                    Phone = model.Phone,
                    PostalCode = model.PostalCode,
                    Address = model.Address,
                    IsActive = model.IsActive
                };

                service.Update(customer);
                AppHelper.SetSuccessMessage($"顧客「{customer.CompanyName}」を更新しました。");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Logger.Error("顧客の更新でエラーが発生しました。", ex);
                ModelState.AddModelError("", AppHelper.GetUserFriendlyErrorMessage(ex, "顧客の更新に失敗しました。しばらくしてから再試行してください。"));
                return View(model);
            }
        }

        // POST: Customer/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var service = GetService();
                service.Delete(id);
                AppHelper.SetSuccessMessage("顧客を無効化しました。");
            }
            catch (Exception ex)
            {
                Logger.Error("顧客の削除でエラーが発生しました。", ex);
                AppHelper.SetErrorMessage("顧客の無効化に失敗しました。");
            }

            return RedirectToAction("Index");
        }
    }
}
