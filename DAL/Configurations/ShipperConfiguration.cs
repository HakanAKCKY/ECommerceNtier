using DAL.Seeds;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Configurations
{
    public class ShipperConfiguration:BaseConfiguration<Shipper>
    {
        public override void Configure(EntityTypeBuilder<Shipper> builder)
        {

            builder
                .Property(shipper => shipper.CompanyName)
                .IsRequired(true).HasMaxLength(255);

            builder.Property(shipper => shipper.PhoneNumber)
                .IsRequired(false).HasMaxLength(20);

            //Order ilişkisi
            builder.HasMany(shipper => shipper.Orders)
                .WithOne(order => order.Shipper)
                .HasForeignKey(order => order.ShipperId)
                .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);

            builder.HasData(ShipperSeed.Seed());

            base.Configure(builder);
        }
    }
}
