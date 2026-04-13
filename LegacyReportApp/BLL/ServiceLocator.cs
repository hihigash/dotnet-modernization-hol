using System;
using System.Collections.Generic;
using System.Web;
using LegacyReportApp.DAL;
using log4net;

namespace LegacyReportApp.BLL
{
    /// <summary>
    /// Service Locator パターン（Anti-pattern）
    /// Upgrade Agent が Built-in DI に変換する対象
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ServiceLocator));
        private static readonly Dictionary<Type, Func<object>> _registrations = new Dictionary<Type, Func<object>>();
        private static bool _initialized = false;

        public static void Initialize()
        {
            Logger.Info("ServiceLocator を初期化しています...");

            Register<AppDbContext>(() => new AppDbContext());
            Register<CustomerRepository>(() => new CustomerRepository(Resolve<AppDbContext>()));
            Register<ProductRepository>(() => new ProductRepository(Resolve<AppDbContext>()));
            Register<EstimateRepository>(() => new EstimateRepository(Resolve<AppDbContext>()));
            Register<InvoiceRepository>(() => new InvoiceRepository(Resolve<AppDbContext>()));
            Register<ICustomerService>(() => new CustomerService());
            Register<IProductService>(() => new ProductService());
            Register<IEstimateService>(() => new EstimateService());
            Register<IInvoiceService>(() => new InvoiceService());

            _initialized = true;
            Logger.Info("ServiceLocator の初期化が完了しました。");
        }

        public static void Register<T>(Func<object> factory)
        {
            _registrations[typeof(T)] = factory;
        }

        public static T Resolve<T>()
        {
            if (!_initialized)
                throw new InvalidOperationException("ServiceLocator が初期化されていません。Application_Start で Initialize() を呼び出してください。");

            if (_registrations.TryGetValue(typeof(T), out var factory))
            {
                return (T)factory();
            }

            throw new InvalidOperationException($"型 '{typeof(T).FullName}' は ServiceLocator に登録されていません。");
        }

        /// <summary>
        /// HttpContext のアイテムからスコープ付きインスタンスを取得（リクエスト単位）
        /// </summary>
        public static T ResolvePerRequest<T>() where T : class
        {
            var key = typeof(T).FullName;
            var httpContext = HttpContext.Current;

            if (httpContext == null)
            {
                Logger.Warn("HttpContext.Current が null です。新しいインスタンスを作成します。");
                return Resolve<T>();
            }

            if (httpContext.Items[key] is T existing)
            {
                return existing;
            }

            var instance = Resolve<T>();
            httpContext.Items[key] = instance;
            return instance;
        }
    }
}
