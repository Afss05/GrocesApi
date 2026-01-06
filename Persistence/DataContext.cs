using Microsoft.EntityFrameworkCore;
using Domain;

namespace Persistence
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<CartItemMaster> CartItemMaster { get; set; }
        public DbSet<CartMaster> CartMaster { get; set; }
        public DbSet<CustomerAbsenceSchedule> CustomerAbsenceSchedule { get; set; }
        public DbSet<DeliveryFrequency> DeliveryFrequency { get; set; }
        public DbSet<DeliveryPersonDetails> DeliveryPersonDetails { get; set; }
        public DbSet<FaqMaster> FaqMaster { get; set; }
        public DbSet<IdentityMaster> IdentityMaster { get; set; }
        public DbSet<OrderItemMaster> OrderItemMaster { get; set; }
        public DbSet<OrderMaster> OrderMaster { get; set; }
        public DbSet<OtpVerificationMaster> OtpVerificationMaster { get; set; }
        public DbSet<PaymentModeMaster> PaymentModeMaster { get; set; }
        public DbSet<ProdcutBrandMaster> ProdcutBrandMaster { get; set; }
        public DbSet<ProductCategoryMaster> ProductCategoryMaster { get; set; }
        public DbSet<ProductDiscount> ProductDiscount { get; set; }
        public DbSet<ProductDiscountMaster> ProductDiscountMaster { get; set; }
        public DbSet<ProductFormMaster> ProductFormMaster { get; set; }
        public DbSet<ProductMaster> ProductMaster { get; set; }
        public DbSet<ProductQuantityMaster> ProductQuantityMaster { get; set; }
        public DbSet<ProductsPrice> ProductsPrice { get; set; }
        public DbSet<ProductVariantMaster> ProductVariantMaster { get; set; }
        public DbSet<ScheduledOrderMaster> ScheduledOrderMaster { get; set; }
        public DbSet<StoreMaster> StoreMaster { get; set; }
        public DbSet<TemplateItemMaster> TemplateItemMaster { get; set; }
        public DbSet<TemplateMaster> TemplateMaster { get; set; }
        public DbSet<UserAddressMaster> UserAddressMaster { get; set; }
        public DbSet<UserMaster> UserMaster { get; set; }
        public DbSet<VendorMaster> VendorMaster { get; set; }

    }
}