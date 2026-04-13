using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using LegacyReportApp.Models;

namespace LegacyReportApp.DAL
{
    public class EstimateRepository : GenericRepository<Estimate>
    {
        public EstimateRepository(AppDbContext context) : base(context)
        {
        }

        public Estimate GetWithDetails(int id)
        {
            return DbSet
                .Include(e => e.Customer)
                .Include(e => e.Details)
                .Include(e => e.Details.Select(d => d.Product))
                .FirstOrDefault(e => e.Id == id);
        }

        public IEnumerable<Estimate> SearchEstimates(string keyword = null, string status = null,
            DateTime? dateFrom = null, DateTime? dateTo = null, int? customerId = null)
        {
            var query = DbSet
                .Include(e => e.Customer)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();
                query = query.Where(e =>
                    e.EstimateNumber.ToLower().Contains(keyword) ||
                    e.Subject.ToLower().Contains(keyword) ||
                    e.Customer.CompanyName.ToLower().Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(e => e.Status == status);
            }

            if (dateFrom.HasValue)
            {
                query = query.Where(e => e.IssueDate >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                query = query.Where(e => e.IssueDate <= dateTo.Value);
            }

            if (customerId.HasValue)
            {
                query = query.Where(e => e.CustomerId == customerId.Value);
            }

            return query.OrderByDescending(e => e.IssueDate)
                .ThenByDescending(e => e.EstimateNumber)
                .ToList();
        }

        public string GetNextEstimateNumber(DateTime date)
        {
            var prefix = "EST-" + date.ToString("yyyyMMdd") + "-";
            var lastNumber = DbSet
                .Where(e => e.EstimateNumber.StartsWith(prefix))
                .OrderByDescending(e => e.EstimateNumber)
                .Select(e => e.EstimateNumber)
                .FirstOrDefault();

            if (lastNumber == null)
                return prefix + "0001";

            var numPart = lastNumber.Substring(prefix.Length);
            var nextNum = int.Parse(numPart) + 1;
            return prefix + nextNum.ToString("D4");
        }

        public int CountByStatus(string status)
        {
            return DbSet.Count(e => e.Status == status);
        }

        public IEnumerable<Estimate> GetRecentEstimates(int count = 10)
        {
            return DbSet
                .Include(e => e.Customer)
                .OrderByDescending(e => e.CreatedAt)
                .Take(count)
                .ToList();
        }
    }
}
