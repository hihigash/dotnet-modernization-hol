using System;
using System.Collections.Generic;
using System.Web;
using LegacyReportApp.DAL;
using LegacyReportApp.Helpers;
using LegacyReportApp.Models;
using log4net;

namespace LegacyReportApp.BLL
{
    public class ProductService : IProductService
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ProductService));
        private readonly ProductRepository _repository;

        public ProductService()
        {
            var context = ServiceLocator.ResolvePerRequest<AppDbContext>();
            _repository = new ProductRepository(context);
        }

        public Product GetById(int id)
        {
            return _repository.GetById(id);
        }

        public Product GetByCode(string code)
        {
            return _repository.GetByCode(code);
        }

        public IEnumerable<Product> GetAll()
        {
            return _repository.GetAll();
        }

        public IEnumerable<Product> GetActiveProducts()
        {
            return _repository.GetActiveProducts();
        }

        public IEnumerable<Product> Search(string keyword, string category = null)
        {
            Logger.InfoFormat("商品を検索します: keyword={0}, category={1}", keyword, category);
            return _repository.SearchProducts(keyword, category);
        }

        public IEnumerable<string> GetCategories()
        {
            return _repository.GetCategories();
        }

        public void Create(Product product)
        {
            if (string.IsNullOrEmpty(product.Category))
            {
                product.Category = "その他";
            }

            product.CreatedAt = DateTime.Now;
            product.UpdatedAt = DateTime.Now;

            _repository.Add(product);
            _repository.SaveChanges();

            Logger.InfoFormat("商品を作成しました: {0} ({1})", product.ProductName, product.ProductCode);
            HttpContext.Current.Session["SuccessMessage"] = $"商品「{product.ProductName}」を登録しました。";
        }

        public void Update(Product product)
        {
            var existing = _repository.GetById(product.Id);
            if (existing == null)
                throw new InvalidOperationException("指定された商品が見つかりません。");

            existing.ProductCode = product.ProductCode;
            existing.ProductName = product.ProductName;
            existing.Description = product.Description;
            existing.UnitPrice = product.UnitPrice;
            existing.TaxRate = product.TaxRate;
            existing.Category = product.Category;
            existing.IsActive = product.IsActive;
            existing.UpdatedAt = DateTime.Now;

            _repository.SaveChanges();

            Logger.InfoFormat("商品を更新しました: {0} ({1})", existing.ProductName, existing.ProductCode);
        }

        public void Delete(int id)
        {
            var product = _repository.GetById(id);
            if (product == null)
                throw new InvalidOperationException("指定された商品が見つかりません。");

            product.IsActive = false;
            product.UpdatedAt = DateTime.Now;
            _repository.SaveChanges();

            Logger.InfoFormat("商品を無効化しました: {0} ({1})", product.ProductName, product.ProductCode);
        }

        public bool IsCodeUnique(string code, int? excludeId = null)
        {
            return _repository.IsCodeUnique(code, excludeId);
        }
    }
}
