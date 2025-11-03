using DAL.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Configurations
{
    public class ProductConfiguration:BaseConfiguration<Product>
    {
        public override void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.ProductName).IsRequired(true).HasMaxLength(255);
            builder.Property(x => x.Description).IsRequired(false).HasMaxLength(500);
            builder.Property(x => x.UnitPrice).IsRequired(true).HasColumnType("money");
            builder.Property(x => x.UnitsInStock).IsRequired(true);
            builder.Property(x => x.ImagePath).IsRequired(false).HasMaxLength(255);


            builder.HasData(ProductSeed.Seed());
            base.Configure(builder);
        }
    }
}
