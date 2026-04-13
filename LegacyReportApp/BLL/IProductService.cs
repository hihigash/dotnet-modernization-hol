using System.Collections.Generic;
using LegacyReportApp.Models;

namespace LegacyReportApp.BLL
{
    public interface IProductService
    {
        Product GetById(int id);
        Product GetByCode(string code);
        IEnumerable<Product> GetAll();
        IEnumerable<Product> GetActiveProducts();
        IEnumerable<Product> Search(string keyword, string category = null);
        IEnumerable<string> GetCategories();
        void Create(Product product);
        void Update(Product product);
        void Delete(int id);
        bool IsCodeUnique(string code, int? excludeId = null);
    }
}
