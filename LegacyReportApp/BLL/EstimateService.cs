using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LegacyReportApp.DAL;
using LegacyReportApp.Helpers;
using LegacyReportApp.Models;
using LegacyReportApp.ViewModels;
using log4net;

namespace LegacyReportApp.BLL
{
    public class EstimateService : IEstimateService
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(EstimateService));
        private readonly EstimateRepository _repository;
        private readonly ProductRepository _productRepository;

        public EstimateService()
        {
            var context = ServiceLocator.ResolvePerRequest<AppDbContext>();
            _repository = new EstimateRepository(context);
            _productRepository = new ProductRepository(context);
        }

        public Estimate GetById(int id)
        {
            return _repository.GetById(id);
        }

        public Estimate GetWithDetails(int id)
        {
            return _repository.GetWithDetails(id);
        }

        public IEnumerable<Estimate> Search(string keyword = null, string status = null,
            DateTime? dateFrom = null, DateTime? dateTo = null, int? customerId = null)
        {
            Logger.InfoFormat("見積書を検索します: keyword={0}, status={1}, dateFrom={2}, dateTo={3}",
                keyword, status, dateFrom, dateTo);
            return _repository.SearchEstimates(keyword, status, dateFrom, dateTo, customerId);
        }

        public IEnumerable<Estimate> GetRecentEstimates(int count = 10)
        {
            return _repository.GetRecentEstimates(count);
        }

        public void Create(EstimateViewModel model)
        {
            var estimate = new Estimate
            {
                EstimateNumber = GenerateNumber(model.IssueDate),
                CustomerId = model.CustomerId,
                IssueDate = model.IssueDate,
                ExpiryDate = model.ExpiryDate,
                Subject = model.Subject,
                Notes = model.Notes,
                Status = EstimateStatus.Draft,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                CreatedBy = AppHelper.GetCurrentUserName()
            };

            decimal subTotal = 0;
            decimal taxAmount = 0;

            if (model.Details != null)
            {
                int sortOrder = 1;
                foreach (var detail in model.Details)
                {
                    var product = _productRepository.GetById(detail.ProductId);
                    if (product == null) continue;

                    var amount = detail.UnitPrice * detail.Quantity;
                    var tax = Math.Floor(amount * detail.TaxRate);

                    estimate.Details.Add(new EstimateDetail
                    {
                        ProductId = detail.ProductId,
                        ProductName = product.ProductName,
                        Quantity = detail.Quantity,
                        UnitPrice = detail.UnitPrice,
                        TaxRate = detail.TaxRate,
                        Amount = amount,
                        SortOrder = sortOrder++
                    });

                    subTotal += amount;
                    taxAmount += tax;
                }
            }

            estimate.SubTotal = subTotal;
            estimate.TaxAmount = taxAmount;
            estimate.TotalAmount = subTotal + taxAmount;

            _repository.Add(estimate);
            _repository.SaveChanges();

            Logger.InfoFormat("見積書を作成しました: {0} (金額: {1:N0}円)", estimate.EstimateNumber, estimate.TotalAmount);

            // Session にメッセージを設定（レガシーパターン）
            if (HttpContext.Current != null && HttpContext.Current.Session != null)
            {
                HttpContext.Current.Session["SuccessMessage"] = $"見積書「{estimate.EstimateNumber}」を作成しました。";
            }
        }

        public void UpdateStatus(int id, string status)
        {
            var estimate = _repository.GetById(id);
            if (estimate == null)
                throw new InvalidOperationException("指定された見積書が見つかりません。");

            estimate.Status = status;
            estimate.UpdatedAt = DateTime.Now;
            _repository.SaveChanges();

            Logger.InfoFormat("見積書のステータスを更新しました: {0} → {1}", estimate.EstimateNumber, status);
        }

        public int CountByStatus(string status)
        {
            return _repository.CountByStatus(status);
        }

        public string GenerateNumber(DateTime date)
        {
            return _repository.GetNextEstimateNumber(date);
        }
    }
}
