using System;
using System.Collections.Generic;
using System.Data.Entity;
using LegacyReportApp.Helpers;
using LegacyReportApp.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace LegacyReportApp.DAL
{
    public class DatabaseInitializer : CreateDatabaseIfNotExists<AppDbContext>
    {
        protected override void Seed(AppDbContext context)
        {
            SeedUsers(context);
            SeedCustomers(context);
            SeedProducts(context);
            SeedEstimatesAndInvoices(context);

            base.Seed(context);
        }

        private void SeedUsers(AppDbContext context)
        {
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));

            // ロール作成
            if (!roleManager.RoleExists(RoleNames.Admin))
                roleManager.Create(new IdentityRole(RoleNames.Admin));
            if (!roleManager.RoleExists(RoleNames.User))
                roleManager.Create(new IdentityRole(RoleNames.User));

            // 管理者ユーザー
            var admin = new ApplicationUser
            {
                UserName = "admin@example.com",
                Email = "admin@example.com",
                DisplayName = "管理者",
                Department = "システム管理部",
                EmailConfirmed = true
            };
            userManager.Create(admin, "Admin@123");
            userManager.AddToRole(admin.Id, RoleNames.Admin);

            // 一般ユーザー
            var user = new ApplicationUser
            {
                UserName = "user@example.com",
                Email = "user@example.com",
                DisplayName = "山田太郎",
                Department = "営業部",
                EmailConfirmed = true
            };
            userManager.Create(user, "User@123");
            userManager.AddToRole(user.Id, RoleNames.User);
        }

        private void SeedCustomers(AppDbContext context)
        {
            var customers = new List<Customer>
            {
                new Customer
                {
                    CustomerCode = "C001",
                    CompanyName = "株式会社テスト商事",
                    Department = "購買部",
                    ContactName = "鈴木一郎",
                    Email = "suzuki@test-shoji.co.jp",
                    Phone = "03-1234-5678",
                    PostalCode = "100-0001",
                    Address = "東京都千代田区千代田1-1-1",
                    CreatedBy = "admin@example.com"
                },
                new Customer
                {
                    CustomerCode = "C002",
                    CompanyName = "合同会社サンプル工業",
                    Department = "総務部",
                    ContactName = "佐藤花子",
                    Email = "sato@sample-kogyo.co.jp",
                    Phone = "06-9876-5432",
                    PostalCode = "530-0001",
                    Address = "大阪府大阪市北区梅田2-2-2",
                    CreatedBy = "admin@example.com"
                },
                new Customer
                {
                    CustomerCode = "C003",
                    CompanyName = "有限会社デモソフト",
                    Department = "開発部",
                    ContactName = "田中次郎",
                    Email = "tanaka@demo-soft.co.jp",
                    Phone = "052-1111-2222",
                    PostalCode = "450-0002",
                    Address = "愛知県名古屋市中村区名駅3-3-3",
                    CreatedBy = "admin@example.com"
                },
                new Customer
                {
                    CustomerCode = "C004",
                    CompanyName = "株式会社北海道物産",
                    Department = "営業部",
                    ContactName = "高橋三郎",
                    Email = "takahashi@hokkaido-bussan.co.jp",
                    Phone = "011-3333-4444",
                    PostalCode = "060-0001",
                    Address = "北海道札幌市中央区北1条西4-4-4",
                    CreatedBy = "admin@example.com"
                },
                new Customer
                {
                    CustomerCode = "C005",
                    CompanyName = "株式会社九州サービス",
                    Department = "経理部",
                    ContactName = "伊藤美咲",
                    Email = "ito@kyushu-service.co.jp",
                    Phone = "092-5555-6666",
                    PostalCode = "810-0001",
                    Address = "福岡県福岡市中央区天神5-5-5",
                    CreatedBy = "admin@example.com"
                }
            };

            customers.ForEach(c => context.Customers.Add(c));
            context.SaveChanges();
        }

        private void SeedProducts(AppDbContext context)
        {
            var products = new List<Product>
            {
                new Product { ProductCode = "P001", ProductName = "コンサルティングサービス（基本）", Description = "IT戦略コンサルティング 基本パッケージ", UnitPrice = 500000m, Category = "サービス" },
                new Product { ProductCode = "P002", ProductName = "システム開発（人月）", Description = "システム開発作業 1人月あたり", UnitPrice = 800000m, Category = "開発" },
                new Product { ProductCode = "P003", ProductName = "サーバー保守（月額）", Description = "サーバー運用保守 月額費用", UnitPrice = 150000m, Category = "保守" },
                new Product { ProductCode = "P004", ProductName = "ネットワーク機器 ルーターA", Description = "企業向けルーター TypeA", UnitPrice = 120000m, Category = "ハードウェア" },
                new Product { ProductCode = "P005", ProductName = "ネットワーク機器 スイッチB", Description = "L3スイッチ 24ポート", UnitPrice = 85000m, Category = "ハードウェア" },
                new Product { ProductCode = "P006", ProductName = "セキュリティ診断サービス", Description = "Webアプリケーション脆弱性診断", UnitPrice = 300000m, Category = "サービス" },
                new Product { ProductCode = "P007", ProductName = "研修サービス（1日）", Description = "技術研修 1日コース", UnitPrice = 200000m, Category = "研修" },
                new Product { ProductCode = "P008", ProductName = "ライセンス費用（年間）", Description = "ソフトウェアライセンス 年間利用料", UnitPrice = 60000m, Category = "ライセンス" },
                new Product { ProductCode = "P009", ProductName = "データ移行作業", Description = "既存システムからのデータ移行作業", UnitPrice = 400000m, Category = "開発" },
                new Product { ProductCode = "P010", ProductName = "ドキュメント作成", Description = "設計書・マニュアル等の作成", UnitPrice = 250000m, Category = "ドキュメント" }
            };

            products.ForEach(p => context.Products.Add(p));
            context.SaveChanges();
        }

        private void SeedEstimatesAndInvoices(AppDbContext context)
        {
            // 見積書1
            var estimate1 = new Estimate
            {
                EstimateNumber = "EST-20240101-0001",
                CustomerId = 1,
                IssueDate = new DateTime(2024, 1, 15),
                ExpiryDate = new DateTime(2024, 2, 14),
                Subject = "社内システムリニューアル案件",
                SubTotal = 2100000m,
                TaxAmount = 210000m,
                TotalAmount = 2310000m,
                Status = EstimateStatus.Accepted,
                CreatedBy = "user@example.com"
            };
            context.Estimates.Add(estimate1);
            context.SaveChanges();

            context.EstimateDetails.Add(new EstimateDetail
            {
                EstimateId = estimate1.Id,
                ProductId = 1,
                ProductName = "コンサルティングサービス（基本）",
                Quantity = 1,
                UnitPrice = 500000m,
                TaxRate = 0.10m,
                Amount = 500000m,
                SortOrder = 1
            });
            context.EstimateDetails.Add(new EstimateDetail
            {
                EstimateId = estimate1.Id,
                ProductId = 2,
                ProductName = "システム開発（人月）",
                Quantity = 2,
                UnitPrice = 800000m,
                TaxRate = 0.10m,
                Amount = 1600000m,
                SortOrder = 2
            });
            context.SaveChanges();

            // 見積書2
            var estimate2 = new Estimate
            {
                EstimateNumber = "EST-20240115-0002",
                CustomerId = 2,
                IssueDate = new DateTime(2024, 1, 20),
                ExpiryDate = new DateTime(2024, 2, 19),
                Subject = "ネットワーク構築案件",
                SubTotal = 490000m,
                TaxAmount = 49000m,
                TotalAmount = 539000m,
                Status = EstimateStatus.Issued,
                CreatedBy = "user@example.com"
            };
            context.Estimates.Add(estimate2);
            context.SaveChanges();

            context.EstimateDetails.Add(new EstimateDetail
            {
                EstimateId = estimate2.Id,
                ProductId = 4,
                ProductName = "ネットワーク機器 ルーターA",
                Quantity = 2,
                UnitPrice = 120000m,
                TaxRate = 0.10m,
                Amount = 240000m,
                SortOrder = 1
            });
            context.EstimateDetails.Add(new EstimateDetail
            {
                EstimateId = estimate2.Id,
                ProductId = 5,
                ProductName = "ネットワーク機器 スイッチB",
                Quantity = 2,
                UnitPrice = 85000m,
                TaxRate = 0.10m,
                Amount = 170000m,
                SortOrder = 2
            });
            context.EstimateDetails.Add(new EstimateDetail
            {
                EstimateId = estimate2.Id,
                ProductId = 3,
                ProductName = "サーバー保守（月額）",
                Quantity = 1,
                UnitPrice = 80000m,
                TaxRate = 0.10m,
                Amount = 80000m,
                SortOrder = 3
            });
            context.SaveChanges();

            // 請求書1（見積書1から変換）
            var invoice1 = new Invoice
            {
                InvoiceNumber = "INV-20240201-0001",
                EstimateId = estimate1.Id,
                CustomerId = 1,
                IssueDate = new DateTime(2024, 2, 1),
                DueDate = new DateTime(2024, 3, 2),
                Subject = "社内システムリニューアル案件",
                SubTotal = 2100000m,
                TaxAmount = 210000m,
                TotalAmount = 2310000m,
                Status = InvoiceStatus.Issued,
                CreatedBy = "user@example.com"
            };
            context.Invoices.Add(invoice1);
            context.SaveChanges();

            context.InvoiceDetails.Add(new InvoiceDetail
            {
                InvoiceId = invoice1.Id,
                ProductId = 1,
                ProductName = "コンサルティングサービス（基本）",
                Quantity = 1,
                UnitPrice = 500000m,
                TaxRate = 0.10m,
                Amount = 500000m,
                SortOrder = 1
            });
            context.InvoiceDetails.Add(new InvoiceDetail
            {
                InvoiceId = invoice1.Id,
                ProductId = 2,
                ProductName = "システム開発（人月）",
                Quantity = 2,
                UnitPrice = 800000m,
                TaxRate = 0.10m,
                Amount = 1600000m,
                SortOrder = 2
            });
            context.SaveChanges();
        }
    }
}
