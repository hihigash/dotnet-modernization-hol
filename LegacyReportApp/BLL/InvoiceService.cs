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
    public class InvoiceService : IInvoiceService
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(InvoiceService));
        private readonly InvoiceRepository _repository;
        private readonly EstimateRepository _estimateRepository;
        private readonly ProductRepository _productRepository;

        public InvoiceService()
        {
            var context = ServiceLocator.ResolvePerRequest<AppDbContext>();
            _repository = new InvoiceRepository(context);
            _estimateRepository = new EstimateRepository(context);
            _productRepository = new ProductRepository(context);
        }

        public Invoice GetById(int id)
        {
            return _repository.GetById(id);
        }

        public Invoice GetWithDetails(int id)
        {
            return _repository.GetWithDetails(id);
        }

        public IEnumerable<Invoice> Search(string keyword = null, string status = null,
            DateTime? dateFrom = null, DateTime? dateTo = null, int? customerId = null)
        {
            Logger.InfoFormat("請求書を検索します: keyword={0}, status={1}", keyword, status);
            return _repository.SearchInvoices(keyword, status, dateFrom, dateTo, customerId);
        }

        public IEnumerable<Invoice> GetRecentInvoices(int count = 10)
        {
            return _repository.GetRecentInvoices(count);
        }

        public void CreateFromEstimate(int estimateId)
        {
            var estimate = _estimateRepository.GetWithDetails(estimateId);
            if (estimate == null)
                throw new InvalidOperationException("指定された見積書が見つかりません。");

            if (estimate.Status == EstimateStatus.Invoiced)
                throw new InvalidOperationException("この見積書は既に請求済みです。");

            var paymentDays = ConfigHelper.GetAppSettingInt("InvoicePaymentDays", 30);
            var issueDate = DateTime.Today;

            var invoice = new Invoice
            {
                InvoiceNumber = _repository.GetNextInvoiceNumber(issueDate),
                EstimateId = estimateId,
                CustomerId = estimate.CustomerId,
                IssueDate = issueDate,
                DueDate = issueDate.AddDays(paymentDays),
                Subject = estimate.Subject,
                SubTotal = estimate.SubTotal,
                TaxAmount = estimate.TaxAmount,
                TotalAmount = estimate.TotalAmount,
                Notes = estimate.Notes,
                Status = InvoiceStatus.Draft,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                CreatedBy = AppHelper.GetCurrentUserName()
            };

            foreach (var detail in estimate.Details.OrderBy(d => d.SortOrder))
            {
                invoice.Details.Add(new InvoiceDetail
                {
                    ProductId = detail.ProductId,
                    ProductName = detail.ProductName,
                    Quantity = detail.Quantity,
                    UnitPrice = detail.UnitPrice,
                    TaxRate = detail.TaxRate,
                    Amount = detail.Amount,
                    SortOrder = detail.SortOrder
                });
            }

            _repository.Add(invoice);

            // 見積書のステータスを更新
            estimate.Status = EstimateStatus.Invoiced;
            estimate.UpdatedAt = DateTime.Now;

            _repository.SaveChanges();

            Logger.InfoFormat("見積書 {0} から請求書 {1} を作成しました。", estimate.EstimateNumber, invoice.InvoiceNumber);

            if (HttpContext.Current?.Session != null)
            {
                HttpContext.Current.Session["SuccessMessage"] = $"請求書「{invoice.InvoiceNumber}」を作成しました。";
            }
        }

        public void Create(InvoiceViewModel model)
        {
            var invoice = new Invoice
            {
                InvoiceNumber = _repository.GetNextInvoiceNumber(model.IssueDate),
                CustomerId = model.CustomerId,
                IssueDate = model.IssueDate,
                DueDate = model.DueDate,
                Subject = model.Subject,
                Notes = model.Notes,
                Status = InvoiceStatus.Draft,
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

                    invoice.Details.Add(new InvoiceDetail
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

            invoice.SubTotal = subTotal;
            invoice.TaxAmount = taxAmount;
            invoice.TotalAmount = subTotal + taxAmount;

            _repository.Add(invoice);
            _repository.SaveChanges();

            Logger.InfoFormat("請求書を作成しました: {0} (金額: {1:N0}円)", invoice.InvoiceNumber, invoice.TotalAmount);
        }

        public void UpdateStatus(int id, string status)
        {
            var invoice = _repository.GetById(id);
            if (invoice == null)
                throw new InvalidOperationException("指定された請求書が見つかりません。");

            invoice.Status = status;
            invoice.UpdatedAt = DateTime.Now;
            _repository.SaveChanges();

            Logger.InfoFormat("請求書のステータスを更新しました: {0} → {1}", invoice.InvoiceNumber, status);
        }

        public int CountByStatus(string status)
        {
            return _repository.CountByStatus(status);
        }

        public decimal GetTotalAmountByStatus(string status)
        {
            return _repository.GetTotalAmountByStatus(status);
        }
    }
}
