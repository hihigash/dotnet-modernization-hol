using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using LegacyReportApp.Models;

namespace LegacyReportApp.DAL
{
    public class InvoiceRepository : GenericRepository<Invoice>
    {
        public InvoiceRepository(AppDbContext context) : base(context)
        {
        }

        public Invoice GetWithDetails(int id)
        {
            return DbSet
                .Include(i => i.Customer)
                .Include(i => i.Estimate)
                .Include(i => i.Details)
                .Include(i => i.Details.Select(d => d.Product))
                .FirstOrDefault(i => i.Id == id);
        }

        public IEnumerable<Invoice> SearchInvoices(string keyword = null, string status = null,
            DateTime? dateFrom = null, DateTime? dateTo = null, int? customerId = null)
        {
            var query = DbSet
                .Include(i => i.Customer)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();
                query = query.Where(i =>
                    i.InvoiceNumber.ToLower().Contains(keyword) ||
                    i.Subject.ToLower().Contains(keyword) ||
                    i.Customer.CompanyName.ToLower().Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(i => i.Status == status);
            }

            if (dateFrom.HasValue)
            {
                query = query.Where(i => i.IssueDate >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                query = query.Where(i => i.IssueDate <= dateTo.Value);
            }

            if (customerId.HasValue)
            {
                query = query.Where(i => i.CustomerId == customerId.Value);
            }

            return query.OrderByDescending(i => i.IssueDate)
                .ThenByDescending(i => i.InvoiceNumber)
                .ToList();
        }

        public string GetNextInvoiceNumber(DateTime date)
        {
            var prefix = "INV-" + date.ToString("yyyyMMdd") + "-";
            var lastNumber = DbSet
                .Where(i => i.InvoiceNumber.StartsWith(prefix))
                .OrderByDescending(i => i.InvoiceNumber)
                .Select(i => i.InvoiceNumber)
                .FirstOrDefault();

            if (lastNumber == null)
                return prefix + "0001";

            var numPart = lastNumber.Substring(prefix.Length);
            var nextNum = int.Parse(numPart) + 1;
            return prefix + nextNum.ToString("D4");
        }

        public int CountByStatus(string status)
        {
            return DbSet.Count(i => i.Status == status);
        }

        public IEnumerable<Invoice> GetRecentInvoices(int count = 10)
        {
            return DbSet
                .Include(i => i.Customer)
                .OrderByDescending(i => i.CreatedAt)
                .Take(count)
                .ToList();
        }

        public decimal GetTotalAmountByStatus(string status)
        {
            return DbSet.Where(i => i.Status == status)
                .Select(i => i.TotalAmount)
                .DefaultIfEmpty(0)
                .Sum();
        }
    }
}
