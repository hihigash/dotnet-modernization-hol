using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using LegacyReportApp.Models;

namespace LegacyReportApp.DAL
{
    public class CustomerRepository : GenericRepository<Customer>
    {
        public CustomerRepository(AppDbContext context) : base(context)
        {
        }

        public Customer GetByCode(string customerCode)
        {
            return DbSet.FirstOrDefault(c => c.CustomerCode == customerCode);
        }

        public IEnumerable<Customer> SearchCustomers(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAll().Where(c => c.IsActive).OrderBy(c => c.CustomerCode).ToList();

            keyword = keyword.Trim().ToLower();
            return DbSet.Where(c => c.IsActive &&
                (c.CustomerCode.ToLower().Contains(keyword) ||
                 c.CompanyName.ToLower().Contains(keyword) ||
                 c.ContactName.ToLower().Contains(keyword) ||
                 c.Email.ToLower().Contains(keyword) ||
                 c.Address.ToLower().Contains(keyword)))
                .OrderBy(c => c.CustomerCode)
                .ToList();
        }

        public IEnumerable<Customer> GetActiveCustomers()
        {
            return DbSet.Where(c => c.IsActive).OrderBy(c => c.CompanyName).ToList();
        }

        public bool IsCodeUnique(string customerCode, int? excludeId = null)
        {
            return !DbSet.Any(c => c.CustomerCode == customerCode && (!excludeId.HasValue || c.Id != excludeId.Value));
        }
    }
}
