using System;
using System.Collections.Generic;
using System.Web;
using LegacyReportApp.DAL;
using LegacyReportApp.Helpers;
using LegacyReportApp.Models;
using log4net;

namespace LegacyReportApp.BLL
{
    public class CustomerService : ICustomerService
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(CustomerService));
        private readonly CustomerRepository _repository;

        public CustomerService()
        {
            // ServiceLocator 経由で DbContext を取得
            var context = ServiceLocator.ResolvePerRequest<AppDbContext>();
            _repository = new CustomerRepository(context);
        }

        public Customer GetById(int id)
        {
            Logger.DebugFormat("顧客を取得します: ID={0}", id);
            return _repository.GetById(id);
        }

        public Customer GetByCode(string code)
        {
            return _repository.GetByCode(code);
        }

        public IEnumerable<Customer> GetAll()
        {
            return _repository.GetAll();
        }

        public IEnumerable<Customer> GetActiveCustomers()
        {
            return _repository.GetActiveCustomers();
        }

        public IEnumerable<Customer> Search(string keyword)
        {
            Logger.InfoFormat("顧客を検索します: keyword={0}", keyword);
            return _repository.SearchCustomers(keyword);
        }

        public void Create(Customer customer)
        {
            customer.CreatedAt = DateTime.Now;
            customer.UpdatedAt = DateTime.Now;
            customer.CreatedBy = AppHelper.GetCurrentUserName();

            _repository.Add(customer);
            _repository.SaveChanges();

            Logger.InfoFormat("顧客を作成しました: {0} ({1})", customer.CompanyName, customer.CustomerCode);

            // Session にメッセージを設定（レガシーパターン）
            HttpContext.Current.Session["SuccessMessage"] = $"顧客「{customer.CompanyName}」を登録しました。";
        }

        public void Update(Customer customer)
        {
            var existing = _repository.GetById(customer.Id);
            if (existing == null)
                throw new InvalidOperationException("指定された顧客が見つかりません。");

            existing.CustomerCode = customer.CustomerCode;
            existing.CompanyName = customer.CompanyName;
            existing.Department = customer.Department;
            existing.ContactName = customer.ContactName;
            existing.Email = customer.Email;
            existing.Phone = customer.Phone;
            existing.PostalCode = customer.PostalCode;
            existing.Address = customer.Address;
            existing.IsActive = customer.IsActive;
            existing.UpdatedAt = DateTime.Now;

            _repository.SaveChanges();

            Logger.InfoFormat("顧客を更新しました: {0} ({1})", existing.CompanyName, existing.CustomerCode);
        }

        public void Delete(int id)
        {
            var customer = _repository.GetById(id);
            if (customer == null)
                throw new InvalidOperationException("指定された顧客が見つかりません。");

            // 論理削除
            customer.IsActive = false;
            customer.UpdatedAt = DateTime.Now;
            _repository.SaveChanges();

            Logger.InfoFormat("顧客を無効化しました: {0} ({1})", customer.CompanyName, customer.CustomerCode);
        }

        public bool IsCodeUnique(string code, int? excludeId = null)
        {
            return _repository.IsCodeUnique(code, excludeId);
        }
    }
}
