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
    public class CategoryConfiguration:BaseConfiguration<Category> 
    {
        public override void Configure(EntityTypeBuilder<Category> builder)
        {
            builder
                .Property(category => category.CategoryName)
                .IsRequired(true).HasMaxLength(255);
            builder
            .Property(category => category.Description)
            .IsRequired(false).HasMaxLength(500);

            //Seed Data
            builder.HasData(CategorySeed.Seed());

            base.Configure(builder);
        }
    }
}
