using System.Collections.Generic;
using LegacyReportApp.Models;

namespace LegacyReportApp.BLL
{
    public interface ICustomerService
    {
        Customer GetById(int id);
        Customer GetByCode(string code);
        IEnumerable<Customer> GetAll();
        IEnumerable<Customer> GetActiveCustomers();
        IEnumerable<Customer> Search(string keyword);
        void Create(Customer customer);
        void Update(Customer customer);
        void Delete(int id);
        bool IsCodeUnique(string code, int? excludeId = null);
    }
}
