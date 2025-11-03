using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities;

namespace DAL.Configurations
{
    public  class BaseConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.ID).IsRequired(true);
            builder.Property(x => x.MasterID).IsRequired(true);

            //todo: IPAdress sadece supplier içerisinde özelleştiriliyor. Diper entitylerde sabit olarak kalıyor.
            builder.Property(x => x.IpAddress).IsRequired(true).HasMaxLength(255);


         
            builder.Property(x => x.CreatedDate).IsRequired(true);
            builder.Property(x => x.ModifiedDate).IsRequired(false);
        }
    }
}
