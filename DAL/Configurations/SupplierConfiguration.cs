using DAL.Seeds;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities;

namespace DAL.Configurations
{
    public class SupplierConfiguration:BaseConfiguration<Supplier>
    {
        public override void Configure(EntityTypeBuilder<Supplier> builder)
        {

            builder.Property(x => x.ContactName).IsRequired(true).HasMaxLength(255);
            builder.Property(x => x.CompanyName).IsRequired(true).HasMaxLength(255);
            builder.Property(x => x.Address).IsRequired(false).HasMaxLength(500);
            builder.Property(x => x.PhoneNumber).IsRequired(false).HasMaxLength(11);


            builder.HasData(SupplierSeed.Seed());

            base.Configure(builder);
        }
    }
}
