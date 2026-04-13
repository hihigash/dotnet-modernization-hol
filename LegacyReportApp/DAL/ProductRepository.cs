using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using LegacyReportApp.Models;

namespace LegacyReportApp.DAL
{
    public class ProductRepository : GenericRepository<Product>
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public Product GetByCode(string productCode)
        {
            return DbSet.FirstOrDefault(p => p.ProductCode == productCode);
        }

        public IEnumerable<Product> SearchProducts(string keyword, string category = null)
        {
            var query = DbSet.Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();
                query = query.Where(p =>
                    p.ProductCode.ToLower().Contains(keyword) ||
                    p.ProductName.ToLower().Contains(keyword) ||
                    p.Description.ToLower().Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(p => p.Category == category);
            }

            return query.OrderBy(p => p.ProductCode).ToList();
        }

        public IEnumerable<Product> GetActiveProducts()
        {
            return DbSet.Where(p => p.IsActive).OrderBy(p => p.ProductName).ToList();
        }

        public IEnumerable<string> GetCategories()
        {
            return DbSet.Where(p => p.IsActive && p.Category != null)
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }

        public bool IsCodeUnique(string productCode, int? excludeId = null)
        {
            return !DbSet.Any(p => p.ProductCode == productCode && (!excludeId.HasValue || p.Id != excludeId.Value));
        }
    }
}
