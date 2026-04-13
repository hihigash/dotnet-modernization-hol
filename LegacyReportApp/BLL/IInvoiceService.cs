using System;
using System.Collections.Generic;
using LegacyReportApp.Models;
using LegacyReportApp.ViewModels;

namespace LegacyReportApp.BLL
{
    public interface IInvoiceService
    {
        Invoice GetById(int id);
        Invoice GetWithDetails(int id);
        IEnumerable<Invoice> Search(string keyword = null, string status = null,
            DateTime? dateFrom = null, DateTime? dateTo = null, int? customerId = null);
        IEnumerable<Invoice> GetRecentInvoices(int count = 10);
        void CreateFromEstimate(int estimateId);
        void Create(InvoiceViewModel model);
        void UpdateStatus(int id, string status);
        int CountByStatus(string status);
        decimal GetTotalAmountByStatus(string status);
    }
}
