
using DAL.Configurations;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using Model.Entities.AppUsers;

namespace DAL.Context
{
    public class EcommerceContext:IdentityDbContext<AppUser, AppUserRole,Guid>
    {
        public EcommerceContext()
        {

        }
        public EcommerceContext(DbContextOptions<EcommerceContext> options):base(options) { }
   

        //Dbsets
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        public DbSet<Supplier> Suppliers { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<Shipper> Shippers { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }



        //onConfiguring
        //todo: connectionstrgin ve UseSqlServer UI katmanına taşınacak.


        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{



        //    string defaultConnection = "Server=DESKTOP-EGP7HSN\\SQLEXPRESS;Database=YZL3180_EcommerceDB;User Id=sa;Password=123;TrustServerCertificate=True;";



        //    if (!optionsBuilder.IsConfigured) optionsBuilder.UseSqlServer(defaultConnection);


        //    base.OnConfiguring(optionsBuilder);
        //}

        //onModelCreating
        protected override void OnModelCreating(ModelBuilder builder)
        {
            //Category 
            builder.ApplyConfiguration(new CategoryConfiguration());



            //Product
            builder.ApplyConfiguration(new ProductConfiguration());

            //Supplier
            builder.ApplyConfiguration(new SupplierConfiguration());

            //Order
            builder.ApplyConfiguration(new OrderConfiguration());

            //Shipper
            builder.ApplyConfiguration(new ShipperConfiguration());

            //OrderDetail
            builder.ApplyConfiguration(new OrderDetailConfiguration());


            base.OnModelCreating(builder);
        }
    }
}
