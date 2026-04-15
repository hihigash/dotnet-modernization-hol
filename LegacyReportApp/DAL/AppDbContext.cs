using Microsoft.AspNet.Identity.EntityFramework;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using LegacyReportApp.Models;

namespace LegacyReportApp.DAL
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        // EntityFramework.SqlServer プロバイダーを確実にロードするために必要
        private static readonly System.Data.Entity.SqlServer.SqlProviderServices _sqlInstance =
            System.Data.Entity.SqlServer.SqlProviderServices.Instance;

        public AppDbContext() : base("AppDbContext", throwIfV1Schema: false)
        {
            Configuration.LazyLoadingEnabled = true;
            Configuration.ProxyCreationEnabled = true;
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Estimate> Estimates { get; set; }
        public DbSet<EstimateDetail> EstimateDetails { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceDetail> InvoiceDetails { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // Customer
            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Estimates)
                .WithRequired(e => e.Customer)
                .HasForeignKey(e => e.CustomerId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Invoices)
                .WithRequired(i => i.Customer)
                .HasForeignKey(i => i.CustomerId)
                .WillCascadeOnDelete(false);

            // Estimate
            modelBuilder.Entity<Estimate>()
                .HasMany(e => e.Details)
                .WithRequired(d => d.Estimate)
                .HasForeignKey(d => d.EstimateId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Estimate>()
                .HasMany(e => e.Invoices)
                .WithOptional(i => i.Estimate)
                .HasForeignKey(i => i.EstimateId)
                .WillCascadeOnDelete(false);

            // Invoice
            modelBuilder.Entity<Invoice>()
                .HasMany(i => i.Details)
                .WithRequired(d => d.Invoice)
                .HasForeignKey(d => d.InvoiceId)
                .WillCascadeOnDelete(true);

            // Decimal precision
            modelBuilder.Entity<Product>()
                .Property(p => p.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.TaxRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<EstimateDetail>()
                .Property(d => d.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<EstimateDetail>()
                .Property(d => d.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<InvoiceDetail>()
                .Property(d => d.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<InvoiceDetail>()
                .Property(d => d.Amount)
                .HasPrecision(18, 2);
        }

        public static AppDbContext Create()
        {
            return new AppDbContext();
        }
    }
}
