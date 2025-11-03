using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Configurations
{
    internal class OrderConfiguration: BaseConfiguration<Order>
    {
        public override void Configure(EntityTypeBuilder<Order> builder)
        {

            builder.Property(order => order.OrderNumber)
                .IsRequired(false)
                .HasMaxLength(50);

            builder.Property(order=>order.Address)
                .IsRequired(false)
                .HasMaxLength(500);


            //User ilişkisi
            builder.HasOne(x=>x.User)
                .WithMany(x=>x.Orders)
                .HasForeignKey(x => x.UserId);

            //Shipper ilişkisi
            builder.HasOne(x => x.Shipper)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.ShipperId);

            base.Configure(builder);
        }
    }
}
