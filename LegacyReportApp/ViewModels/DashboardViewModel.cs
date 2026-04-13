using System.Collections.Generic;
using LegacyReportApp.Models;

namespace LegacyReportApp.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalCustomers { get; set; }
        public int TotalProducts { get; set; }

        // 見積書サマリー
        public int EstimateDraftCount { get; set; }
        public int EstimateIssuedCount { get; set; }
        public int EstimateAcceptedCount { get; set; }
        public int EstimateTotalCount { get; set; }

        // 請求書サマリー
        public int InvoiceDraftCount { get; set; }
        public int InvoiceIssuedCount { get; set; }
        public int InvoicePaidCount { get; set; }
        public int InvoiceOverdueCount { get; set; }
        public int InvoiceTotalCount { get; set; }
        public decimal InvoiceIssuedAmount { get; set; }
        public decimal InvoicePaidAmount { get; set; }

        // 最近の帳票
        public IEnumerable<Estimate> RecentEstimates { get; set; }
        public IEnumerable<Invoice> RecentInvoices { get; set; }
    }
}
